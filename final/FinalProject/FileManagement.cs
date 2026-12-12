class FileManagement
{
    private bool isFileThere;
    public void SaveGameFile()
    {
        
    }

    public void GetFileString() //For saving to file
    {
        
    }

    public void LoadGameFile()
    {
        
    }

    public bool ValidGameFileChecker()
    {
        if (isFileThere)
        {
            return isFileThere;
        }
        else
        {
            Console.WriteLine("No save file detected!");
            return false;
        }
    }
}