using RequestAccountingSystem.Core;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading;

namespace RequestAccountingSystem.Search
{
    public abstract class RequestException : Exception
    {
        public string Context { get; private set; }
        protected RequestException(string context, string message, Exception cause = null) : base(message, cause)
        { Context = context; }
    }
    public sealed class InputError : RequestException
    {
        public InputError(string field) : base(field, "Проверьте введённое значение.") { }
    }
    public sealed class FileError : RequestException
    {
        public FileError(string code, Exception cause) : base(code,
            code == "missing" ? "Файл не найден." : "Не удалось открыть файл заявок.", cause) { }
    }
    public sealed class DataError : RequestException
    {
        public DataError(string code, Exception cause = null) : base(code, "Проверьте данные заявки.", cause) { }
    }

    public sealed class RequestFile
    {
        private readonly Func<string,TextReader> open;
        private readonly Action<int> pause;
        public RequestFile() : this(path => new StreamReader(path, new UTF8Encoding(false,true)), Thread.Sleep) { }
        public RequestFile(Func<string,TextReader> open, Action<int> pause)
        {
            this.open = open ?? throw new InputError("reader");
            this.pause = pause ?? throw new InputError("pause");
        }

        public List<Request> Load(string path)
        {
            if (string.IsNullOrWhiteSpace(path)) throw new InputError("path");
            for (int attempt=1; ; attempt++)
            {
                try
                {
                    using (TextReader reader = open(path))
                    {
                        if (reader == null) throw new DataError("reader");
                        var rows = new List<Request>();
                        var ids = new HashSet<int>();
                        string line;
                        int number = 0;
                        while ((line = reader.ReadLine()) != null)
                        {
                            number++;
                            var fields = line.Split(';');
                            int id;
                            if (fields.Length != 3 || !int.TryParse(fields[0], out id) || id < 1 ||
                                string.IsNullOrWhiteSpace(fields[1]) || !ids.Add(id))
                                throw new DataError("line " + number);
                            rows.Add(new Request { Id=id, Title=fields[1].Trim(), Description=fields[2], Status=RequestStatus.New });
                        }
                        return rows;
                    }
                }
                catch (FileNotFoundException e) { throw new FileError("missing",e); }
                catch (DirectoryNotFoundException e) { throw new FileError("missing",e); }
                catch (PathTooLongException e) { throw new FileError("path",e); }
                catch (UnauthorizedAccessException e) { throw new FileError("access",e); }
                catch (DecoderFallbackException e) { throw new DataError("encoding",e); }
                catch (ArgumentException e) { throw new FileError("path",e); }
                catch (NotSupportedException e) { throw new FileError("path",e); }
                catch (IOException e)
                {
                    int code = e.HResult & 65535;
                    if ((code != 32 && code != 33) || attempt >= 3) throw new FileError("io",e);
                    LabLog.Record("WARN","RequestFile","Locked, attempt " + attempt);
                    pause(150 * attempt);
                }
            }
        }

        public List<Request> Find(string path,string query)
        {
            if (string.IsNullOrWhiteSpace(query)) throw new InputError("query");
            return new SearchService(Load(path)).SearchRequests(query);
        }

        public decimal Percent(int found,int total)
        {
            if (total <= 0 || found < 0 || found > total) throw new DataError("count");
            return 100m * found / total;
        }
    }
}
