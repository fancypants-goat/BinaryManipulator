using System;
using System.IO;
using System.Text;

namespace BinaryManipulator
{
    public class Reader : IDisposable
    {
        public readonly string Path;
        public Encoding Encoding { get; private set; }
        private FileStream _fs;
        private BinaryReader _reader;

        private bool _isDisposed = false;

        public Reader(string path)
        {
            Path = path;
            Encoding = Encoding.UTF8;
            CreateReader();
        }

        public Reader(string path, Encoding encoding)
        {
            Path = path;
            Encoding = encoding;
            CreateReader();
        }

        private void CreateReader()
        {
            Console.WriteLine("Opening Reader for file {0}; using the {1} encoding", Path, Encoding.EncodingName);
            _fs = File.OpenRead(Path);
            _reader = new BinaryReader(_fs, Encoding);
        }
        



        public void Shift(long offset)
        {
            _reader.BaseStream.Seek(offset, SeekOrigin.Current);
        }

        public Byte Peek()
        {
            Byte result = _reader.ReadByte();
            Shift(-1);
            return result;
        }
        
        public Byte[] Peek(int count)
        {
            Byte[] result = _reader.ReadBytes(count);
            Shift(-result.Length);
            return result;
        }

        public void SetEncoding(Encoding encoding)
        {
            long currentOffset = _reader.BaseStream.Position;
            _reader.Close();
            
            Encoding = encoding;
            CreateReader();
            Shift(currentOffset);
        }


        
        public Byte ReadByte()
        {
            return _reader.ReadByte();
        }
        
        public Byte[] ReadBytes(int count)
        {
            return _reader.ReadBytes(count);
        }

        public UInt64 ReadUInt64()
        {
            return _reader.ReadUInt64();
        }

        public UInt32 ReadUint32()
        {
            return _reader.ReadUInt32();
        }

        public UInt16 ReadUint16()
        {
            return _reader.ReadUInt16();
        }

        public Int64 ReadInt64()
        {
            return _reader.ReadInt64();
        }

        public Int32 ReadInt32()
        {
            return _reader.ReadInt32();
        }

        public Int16 ReadInt16()
        {
            return _reader.ReadInt16();
        }

        public Single ReadSingle()
        {
            return _reader.ReadSingle();
        }

        public Double ReadDouble()
        {
            return _reader.ReadDouble();
        }
        
        public String ReadString()
        {
            return _reader.ReadString();
        }

        public Char ReadChar()
        {
            return _reader.ReadChar();
        }

        public Boolean ReadBoolean()
        {
            return _reader.ReadBoolean();
        }


        public void Close()
        {
            Console.WriteLine("Closing Reader for file {0}", Path);
            Dispose();
        }
        public void Dispose()
        {
            if (_isDisposed) return;
            
            _fs.Dispose();
            _reader.Dispose();
            
            _isDisposed = true;
            GC.SuppressFinalize(this);
        }

        ~Reader()
        {
            Console.WriteLine("Forgot to Dispose BinaryManipulator.Reader for file {0}", Path);
        }
    }
}