using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Toolbox.Utilities
{
    public enum FileReaderOptions
    {
        None,
        WithEmptySpace
    }
    public class FileReader
    {
        private string _fileName;
        StreamReader _stream;
        bool _verbose = false;

        public bool EndOfStream => _stream.EndOfStream;

        public FileReader(string path, string fileName, bool verbose = false)
        {
            _fileName = fileName;
            _verbose = verbose;
            string pathFile = Path.Combine(path, _fileName);
            if (_verbose) Console.WriteLine($"Reading file : {pathFile}");
            _stream = new StreamReader(pathFile);
        }
        public void Close()
        {
            _stream.Close();
        }
        /// <summary>
        /// Read the next line of the file
        /// </summary>
        /// <returns>string of the readed line</returns>
        public string Read()
        {
            return _stream.ReadLine();
        }

        /// <summary>
        /// Read all the file
        /// </summary>
        /// <returns>list of strings</returns>
        public List<string> ReadAndSplitInto2DList()
        {
            List<string> finalList = new List<string>();
            do
            {
                string line = _stream.ReadLine();
                finalList.Add(line.Trim());
            } while (!_stream.EndOfStream);

            return finalList;
        }
        public string[] ReadToEndAndSplit()
        {

            string[] lines = _stream.ReadToEnd().Split('\n').Select(x => x.Trim()).ToArray();
            return lines;
        }
        public char[][] ReadToEndAndSplitInto2DCharArray(FileReaderOptions option = FileReaderOptions.None)
        {
            if (option == FileReaderOptions.None)
            {
                var lines = _stream.ReadToEnd().Split('\n').Select(x => x.Trim()).ToArray();
                var charArray = lines.Select(x => x.ToArray()).ToArray();
                return charArray;
            }
            else //FileReaderOptions.WithEmptySpace
            {
                var lines = _stream.ReadToEnd().Split('\n');
                var charArray = lines.Select(x => x.ToArray()).ToArray();
                return charArray;
            }
        }

        public List<string> ReadToEndAndSplit(char separator)
        {
            var lines = _stream.ReadToEnd().Split(separator).Select(x => x.Trim()).ToList();
            return lines;
        }
        public string ReadToEnd()
        {
            string line = _stream.ReadToEnd().Trim();
            return line;
        }

        public char ReadChar()
        {
            return (char)_stream.Read();
        }
    }
}

