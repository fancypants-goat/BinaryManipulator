using System;
using System.IO;
using System.Text;

namespace BinaryManipulator
{
    public class Writer : IDisposable
    {
        public readonly string Path;
        public Encoding Encoding { get; private set; }
        private FileStream _fs;
        private BinaryWriter _writer;

        private bool _isDisposed = false;


        public Writer(string path)
        {
            Encoding = Encoding.UTF8;
            Path = path;
            CreateWriter();
        }

        public Writer(string path, Encoding encoding)
        {
            Encoding = encoding;
            Path = path;
            CreateWriter();
        }

        private void CreateWriter()
        {
            Console.WriteLine("Opening Writer for file {0}; using the {1} encoding", Path, Encoding.EncodingName);
            _fs = File.OpenWrite(Path);
            _writer = new BinaryWriter(_fs, Encoding);
        }


        public void Shift(long offset)
        {
            _writer.BaseStream.Seek(offset, SeekOrigin.Current);
        }
        
        public void SetEncoding(Encoding encoding)
        {
            long offset = _writer.BaseStream.Position;
            _writer.Close();

            Encoding = encoding;
            CreateWriter();
            Shift(offset);
        }



        public void Write(Byte value)
        {
            _writer.Write(value);
        }

        public void Write(Byte[] value)
        {
            _writer.Write(value);
        }

        public void Write(UInt64 value)
        {
            _writer.Write(value);
        }

        public void Write(UInt32 value)
        {
            _writer.Write(value);
        }

        public void Write(UInt16 value)
        {
            _writer.Write(value);
        }

        public void Write(Int64 value)
        {
            _writer.Write(value);
        }

        public void Write(Int32 value)
        {
            _writer.Write(value);
        }

        public void Write(Int16 value)
        {
            _writer.Write(value);
        }

        public void Write(Single value)
        {
            _writer.Write(value);
        }

        public void Write(Double value)
        {
            _writer.Write(value);
        }

        public void Write(String value)
        {
            _writer.Write(value);
        }

        public void Write(Char value)
        {
            _writer.Write(value);
        }

        public void Write(Boolean value)
        {
            _writer.Write(value);
        }



        public void Close()
        {
            Console.WriteLine("Closing Writer for file {0}", Path);
            _writer.Flush();
            Dispose();
        }
        
        public void Dispose()
        {
            if (_isDisposed) return;
            
            _fs.Dispose();
            _writer.Dispose();
            
            _isDisposed = true;
            GC.SuppressFinalize(this);
        }

        ~Writer()
        {
            Console.WriteLine("Forgot to Dispose BinaryManipulator.Writer for file {0}", Path);
        }
    }
}