namespace OTUS_Delegates.FileSearch
{
    public class FileArgs : EventArgs
    {
        public string FileName { get; }


        public FileArgs(string fileName)
        {
            FileName = fileName;
        }
    }
}
