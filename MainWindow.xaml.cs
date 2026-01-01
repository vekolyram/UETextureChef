using CUE4Parse.FileProvider;
using CUE4Parse;
using CUE4Parse.UE4.Versions;
using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace UETextureChef
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow
    {
        DefaultFileProvider provider;
        public MainWindow()
        {
            InitializeComponent();
             provider = new DefaultFileProvider(
    directory: "H:\\KARDS\\default\\game\\kards\\Content\\Paks",
    searchOption: SearchOption.TopDirectoryOnly,
    versions: new VersionContainer(EGame.GAME_UE4_LATEST),null);
            provider.Initialize();
            var obj = provider.LoadObject(OBJECT_PATH_HERE); // {GAME}/Content/Folder1/Folder2/PackageName.ObjectName
        }
    }
}