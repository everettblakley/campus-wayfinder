namespace WayFinder
{
    public class MainWindowDesignModel : MainWindowViewModel
    {

        public static MainWindowDesignModel Instance => new MainWindowDesignModel();

        public MainWindowDesignModel()
        {
            IsLoading = false;
        }

    }
}
