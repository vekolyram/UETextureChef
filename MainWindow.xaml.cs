using CUE4Parse.FileProvider;
using CUE4Parse.MappingsProvider;
using CUE4Parse.UE4.Assets;
using CUE4Parse.UE4.Assets.Exports.Texture;
using CUE4Parse.UE4.Assets.Readers;
using CUE4Parse.UE4.Objects.UObject;
using CUE4Parse.UE4.Readers;
using CUE4Parse.UE4.Versions;
using CUE4Parse_Conversion.Sounds;
using CUE4Parse_Conversion.Textures;
using SharpGLTF.Schema2;
using System.IO;
using System.Windows.Shapes;
namespace UETextureChef
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow
    {

        public MainWindow()
        {
            InitializeComponent();
            var ab = new FileUsmapTypeMappingsProvider("H:\\.vscode\\Mappings.usmap");
            string a = "H:\\.vscode\\Fmodel汉化版\\输出\\导出\\kards\\Content\\Assets\\Textures\\Images\\Neutral\\t_production_test";
            using var uassetAr = new FByteArchive(
                "t_production_test.uasset",
                File.ReadAllBytes(a + ".uasset"),
                new VersionContainer(EGame.GAME_UE5_5)
            );
            using var uexpAr = new FByteArchive(
            "t_production_test.uexp",
               File.ReadAllBytes(a + ".uexp"),
             new VersionContainer(EGame.GAME_UE5_5)
            );
            using var ubulkAr = new FByteArchive(
"t_production_test.ubulk",
   File.ReadAllBytes(a + ".ubulk"),
 new VersionContainer(EGame.GAME_UE5_5)
);
            var provider = new DefaultFileProvider("H:\\.vscode\\aaa\\kards\\Content\\Paks", SearchOption.TopDirectoryOnly, true, new VersionContainer(EGame.GAME_UE5_5))
            {
                MappingsContainer = ab
            };
            provider.Initialize();
            var package = new Package(uassetAr,uexpAr,ubulkAr,provider:provider);
            for (var i = 0; i < package.ExportMapLength; i++)
            {
                var exportIndex = new FPackageIndex(package, i + 1);
                var export = exportIndex.ResolvedObject?.Object?.Value;

                if (export is UTexture2D texture2)
                {
                    // 找到了 Texture2D，进行解码  
                    var bitmap = texture2.Decode(ETexturePlatform.DesktopMobile);
                    ;
                    // 使用 decodedTexture...  
                    //Label.Content= $"{decodedTexture.ByteCount}";
                }
            }
          //  var imageData = bitmap.Encode(ETextureFormat.Png, out var extension);
            // 3. 加载并解析uasset  
        }
    }
}