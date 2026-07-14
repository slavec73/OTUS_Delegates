namespace OTUS_Delegates.FileSearch
{
    public class FileSearcher
    {
        public event EventHandler<FileArgs> FileFound;


        public bool Cancel { get; private set; }


        public void Search(string directory)
        {
            Cancel = false;

            SearchDirectory(directory);
        }


        private void SearchDirectory(string directory)
        {
            if (Cancel)
                return;


            foreach (var file in Directory.GetFiles(directory))
            {
                OnFileFound(file);


                if (Cancel)
                    return;
            }


            foreach (var dir in Directory.GetDirectories(directory))
            {
                SearchDirectory(dir);


                if (Cancel)
                    return;
            }
        }


        protected virtual void OnFileFound(string fileName)
        {
            FileFound?.Invoke(
                this,
                new FileArgs(fileName));
        }


        public void Stop()
        {
            Cancel = true;
        }
    }
}
