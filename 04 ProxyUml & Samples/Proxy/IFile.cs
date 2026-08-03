namespace Proxy
{
    public interface IFile
    {
        void Open();
    }
    public class RealFile : IFile
    {
        private readonly string _fileName;

        public RealFile(string fileName)
        {
            _fileName=fileName;
            LoadFromServer();
        }
        private void LoadFromServer() => Console.WriteLine($"Downloading {_fileName} from server...");
        public void Open() => Console.WriteLine($"Opening {_fileName}");
    }
    public class FileProxy : IFile
    {
        private RealFile _realFile;
        private readonly string _fileName;

        public FileProxy(string fileName) => _fileName=fileName;

        public void Open()
        {
            if (_realFile == null)
                _realFile = new RealFile(_fileName);
            _realFile.Open();
        }
    }
}
