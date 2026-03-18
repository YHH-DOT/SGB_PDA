; ModuleID = 'obj\Debug\90\android\marshal_methods.x86_64.ll'
source_filename = "obj\Debug\90\android\marshal_methods.x86_64.ll"
target datalayout = "e-m:e-p270:32:32-p271:32:32-p272:64:64-i64:64-f80:128-n8:16:32:64-S128"
target triple = "x86_64-unknown-linux-android"


%struct.MonoImage = type opaque

%struct.MonoClass = type opaque

%struct.MarshalMethodsManagedClass = type {
	i32,; uint32_t token
	%struct.MonoClass*; MonoClass* klass
}

%struct.MarshalMethodName = type {
	i64,; uint64_t id
	i8*; char* name
}

%class._JNIEnv = type opaque

%class._jobject = type {
	i8; uint8_t b
}

%class._jclass = type {
	i8; uint8_t b
}

%class._jstring = type {
	i8; uint8_t b
}

%class._jthrowable = type {
	i8; uint8_t b
}

%class._jarray = type {
	i8; uint8_t b
}

%class._jobjectArray = type {
	i8; uint8_t b
}

%class._jbooleanArray = type {
	i8; uint8_t b
}

%class._jbyteArray = type {
	i8; uint8_t b
}

%class._jcharArray = type {
	i8; uint8_t b
}

%class._jshortArray = type {
	i8; uint8_t b
}

%class._jintArray = type {
	i8; uint8_t b
}

%class._jlongArray = type {
	i8; uint8_t b
}

%class._jfloatArray = type {
	i8; uint8_t b
}

%class._jdoubleArray = type {
	i8; uint8_t b
}

; assembly_image_cache
@assembly_image_cache = local_unnamed_addr global [0 x %struct.MonoImage*] zeroinitializer, align 8
; Each entry maps hash of an assembly name to an index into the `assembly_image_cache` array
@assembly_image_cache_hashes = local_unnamed_addr constant [208 x i64] [
	i64 15807557958015200, ; 0: FactPDA => 0x3828e3e4da98e0 => 12
	i64 120698629574877762, ; 1: Mono.Android => 0x1accec39cafe242 => 16
	i64 196720943101637631, ; 2: System.Linq.Expressions.dll => 0x2bae4a7cd73f3ff => 93
	i64 687654259221141486, ; 3: Xamarin.GooglePlayServices.Base => 0x98b09e7c92917ee => 64
	i64 702024105029695270, ; 4: System.Drawing.Common => 0x9be17343c0e7726 => 84
	i64 799765834175365804, ; 5: System.ComponentModel.dll => 0xb1956c9f18442ac => 3
	i64 940822596282819491, ; 6: System.Transactions => 0xd0e792aa81923a3 => 81
	i64 996343623809489702, ; 7: Xamarin.Forms.Platform => 0xdd3b93f3b63db26 => 62
	i64 1000557547492888992, ; 8: Mono.Security.dll => 0xde2b1c9cba651a0 => 90
	i64 1024351625343947416, ; 9: CarouselView.FormsPlugin.Android.dll => 0xe373a6041b85298 => 8
	i64 1342439039765371018, ; 10: Xamarin.Android.Support.Fragment => 0x12a14d31b1d4d88a => 46
	i64 1400031058434376889, ; 11: Plugin.Permissions.dll => 0x136de8d4787ec4b9 => 22
	i64 1425944114962822056, ; 12: System.Runtime.Serialization.dll => 0x13c9f89e19eaf3a8 => 33
	i64 1480970664966385785, ; 13: XLabs.Core.dll => 0x148d76f928187079 => 67
	i64 1507091876539346714, ; 14: Plugin.SimpleAudioPlayer.Abstractions => 0x14ea4413a9012f1a => 25
	i64 1731380447121279447, ; 15: Newtonsoft.Json => 0x18071957e9b889d7 => 19
	i64 1744702963312407042, ; 16: Xamarin.Android.Support.v7.AppCompat => 0x18366e19eeceb202 => 50
	i64 1783757343580445821, ; 17: System.IdentityModel.dll => 0x18c12dda6d9b5c7d => 30
	i64 1808110659757781871, ; 18: CarouselView.FormsPlugin.Abstractions.dll => 0x1917b310b575b36f => 7
	i64 1851023096238382887, ; 19: CarouselView.FormsPlugin.Android => 0x19b027b2ea551f27 => 8
	i64 1860886102525309849, ; 20: Xamarin.Android.Support.v7.RecyclerView.dll => 0x19d3320d047b7399 => 54
	i64 1938067011858688285, ; 21: Xamarin.Android.Support.v4.dll => 0x1ae565add0bd691d => 49
	i64 2133195048986300728, ; 22: Newtonsoft.Json.dll => 0x1d9aa1984b735138 => 19
	i64 2284400282711631002, ; 23: System.Web.Services => 0x1fb3d1f42fd4249a => 88
	i64 2427608535807450384, ; 24: Com.Android.DeskClock => 0x21b09919ee825d10 => 9
	i64 2489738558632930771, ; 25: Acr.UserDialogs.dll => 0x228d540722e8add3 => 5
	i64 2497223385847772520, ; 26: System.Runtime => 0x22a7eb7046413568 => 32
	i64 2592350477072141967, ; 27: System.Xml.dll => 0x23f9e10627330e8f => 35
	i64 2624866290265602282, ; 28: mscorlib.dll => 0x246d65fbde2db8ea => 18
	i64 2642180066339582676, ; 29: CarouselView.FormsPlugin.Abstractions => 0x24aae8c57ec9f2d4 => 7
	i64 2801558180824670388, ; 30: Plugin.CurrentActivity.dll => 0x26e1225279a4e0b4 => 20
	i64 2960931600190307745, ; 31: Xamarin.Forms.Core => 0x2917579a49927da1 => 59
	i64 3022227708164871115, ; 32: Xamarin.Android.Support.Media.Compat.dll => 0x29f11c168f8293cb => 47
	i64 3106852385031680087, ; 33: System.Runtime.Serialization.Xml => 0x2b1dc1c88b637057 => 103
	i64 3184279552076006120, ; 34: XLabs.Core => 0x2c30d561af07c2e8 => 67
	i64 3364695309916733813, ; 35: Xamarin.Firebase.Common => 0x2eb1cc8eb5028175 => 56
	i64 3411255996856937470, ; 36: Xamarin.GooglePlayServices.Basement => 0x2f5737416a942bfe => 65
	i64 3421039665716491404, ; 37: XLabs.Serialization.dll => 0x2f79f973558d748c => 73
	i64 3531994851595924923, ; 38: System.Numerics => 0x31042a9aade235bb => 80
	i64 3571415421602489686, ; 39: System.Runtime.dll => 0x319037675df7e556 => 32
	i64 3609787854626478660, ; 40: Plugin.CurrentActivity => 0x32188aeda587da44 => 20
	i64 3716579019761409177, ; 41: netstandard.dll => 0x3393f0ed5c8c5c99 => 82
	i64 3953705865940352863, ; 42: XLabs.Platform.dll => 0x36de628995c0bf5f => 71
	i64 4009997192427317104, ; 43: System.Runtime.Serialization.Primitives => 0x37a65f335cf1a770 => 102
	i64 4154383907710350974, ; 44: System.ComponentModel => 0x39a7562737acb67e => 3
	i64 4187479170553454871, ; 45: System.Linq.Expressions => 0x3a1cea1e912fa117 => 93
	i64 4247996603072512073, ; 46: Xamarin.GooglePlayServices.Tasks => 0x3af3ea6755340049 => 66
	i64 4255796613242758200, ; 47: zxing.portable => 0x3b0fa078b8a52438 => 77
	i64 4264996749430196783, ; 48: Xamarin.Android.Support.Transition.dll => 0x3b304ff259fb8a2f => 48
	i64 4292233171264798357, ; 49: ZXing.Net.Mobile.Core.dll => 0x3b911353fa62fe95 => 74
	i64 4525561845656915374, ; 50: System.ServiceModel.Internals => 0x3ece06856b710dae => 91
	i64 4641342514663044372, ; 51: XLabs.Ioc.dll => 0x40695c6d1b68b514 => 70
	i64 4787698391273820780, ; 52: Plugin.Settings.Abstractions => 0x427152520f95d26c => 23
	i64 5081566143765835342, ; 53: System.Resources.ResourceManager.dll => 0x4685597c05d06e4e => 2
	i64 5099468265966638712, ; 54: System.Resources.ResourceManager => 0x46c4f35ea8519678 => 2
	i64 5142919913060024034, ; 55: Xamarin.Forms.Platform.Android.dll => 0x475f52699e39bee2 => 61
	i64 5202753749449073649, ; 56: Plugin.Media => 0x4833e4f841be63f1 => 21
	i64 5233983725610684227, ; 57: FastAndroidCamera => 0x48a2d877b5334f43 => 13
	i64 5439315836349573567, ; 58: Xamarin.Android.Support.Animated.Vector.Drawable.dll => 0x4b7c54ef36c5e9bf => 40
	i64 5446034149219586269, ; 59: System.Diagnostics.Debug => 0x4b94333452e150dd => 97
	i64 5507995362134886206, ; 60: System.Core.dll => 0x4c705499688c873e => 28
	i64 5655995608527325224, ; 61: Com.ViewPagerIndicator.dll => 0x4e7e220a0970c828 => 10
	i64 5767696078500135884, ; 62: Xamarin.Android.Support.Annotations.dll => 0x500af9065b6a03cc => 41
	i64 5767749323661124970, ; 63: ZXing.Net.Mobile.Core => 0x500b29737652256a => 74
	i64 6085203216496545422, ; 64: Xamarin.Forms.Platform.dll => 0x5472fc15a9574e8e => 62
	i64 6086316965293125504, ; 65: FormsViewGroup.dll => 0x5476f10882baef80 => 14
	i64 6300241346327543539, ; 66: Xamarin.Firebase.Iid => 0x576ef41fd714fef3 => 57
	i64 6405879832841858445, ; 67: Xamarin.Android.Support.Vector.Drawable.dll => 0x58e641c4a660ad8d => 55
	i64 6437453774371681866, ; 68: Xamarin.Android.Support.v7.Palette => 0x59566e19c76bf64a => 53
	i64 6489849135769361525, ; 69: XLabs.Forms.Droid.dll => 0x5a1093677f689c75 => 69
	i64 6588599331800941662, ; 70: Xamarin.Android.Support.v4 => 0x5b6f682f335f045e => 49
	i64 6591024623626361694, ; 71: System.Web.Services.dll => 0x5b7805f9751a1b5e => 88
	i64 6876862101832370452, ; 72: System.Xml.Linq => 0x5f6f85a57d108914 => 36
	i64 7164916624638427275, ; 73: Xamarin.Android.Support.v7.MediaRouter.dll => 0x636ee5b570dd408b => 52
	i64 7270811800166795866, ; 74: System.Linq => 0x64e71ccf51a90a5a => 96
	i64 7338192458477945005, ; 75: System.Reflection => 0x65d67f295d0740ad => 95
	i64 7488575175965059935, ; 76: System.Xml.Linq.dll => 0x67ecc3724534ab5f => 36
	i64 7489048572193775167, ; 77: System.ObjectModel => 0x67ee71ff6b419e3f => 92
	i64 7635363394907363464, ; 78: Xamarin.Forms.Core.dll => 0x69f6428dc4795888 => 59
	i64 7654504624184590948, ; 79: System.Net.Http => 0x6a3a4366801b8264 => 31
	i64 7756872866845095010, ; 80: Xamarin.Forms.DataGrid.dll => 0x6ba5f2c6542af462 => 60
	i64 7820441508502274321, ; 81: System.Data => 0x6c87ca1e14ff8111 => 79
	i64 7875371864198757046, ; 82: AndHUD.dll => 0x6d4af0fc27ac3ab6 => 6
	i64 7879037620440914030, ; 83: Xamarin.Android.Support.v7.AppCompat.dll => 0x6d57f6f88a51d86e => 50
	i64 8003488281596490781, ; 84: Xamarin.Android.Support.v7.MediaRouter => 0x6f121a30148f741d => 52
	i64 8044118961405839122, ; 85: System.ComponentModel.Composition => 0x6fa2739369944712 => 87
	i64 8064050204834738623, ; 86: System.Collections.dll => 0x6fe942efa61731bf => 27
	i64 8101777744205214367, ; 87: Xamarin.Android.Support.Annotations => 0x706f4beeec84729f => 41
	i64 8103644804370223335, ; 88: System.Data.DataSetExtensions.dll => 0x7075ee03be6d50e7 => 83
	i64 8113615946733131500, ; 89: System.Reflection.Extensions => 0x70995ab73cf916ec => 4
	i64 8167236081217502503, ; 90: Java.Interop.dll => 0x7157d9f1a9b8fd27 => 15
	i64 8185542183669246576, ; 91: System.Collections => 0x7198e33f4794aa70 => 27
	i64 8290740647658429042, ; 92: System.Runtime.Extensions => 0x730ea0b15c929a72 => 98
	i64 8385935383968044654, ; 93: Xamarin.Android.Arch.Lifecycle.Runtime.dll => 0x7460d3cd16cb566e => 39
	i64 8428678171113854126, ; 94: Xamarin.Firebase.Iid.dll => 0x74f8ae23bb5494ae => 57
	i64 8465511506719290632, ; 95: Xamarin.Firebase.Messaging.dll => 0x757b89dcf7fc3508 => 58
	i64 8537064613166331693, ; 96: Plugin.SimpleAudioPlayer.dll => 0x7679bf08cc56372d => 26
	i64 8626175481042262068, ; 97: Java.Interop => 0x77b654e585b55834 => 15
	i64 8650936586195284951, ; 98: ExifLib => 0x780e4cfd9299b3d7 => 11
	i64 8684531736582871431, ; 99: System.IO.Compression.FileSystem => 0x7885a79a0fa0d987 => 86
	i64 8747388101076821409, ; 100: XLabs.Forms.dll => 0x7964f721dd29a5a1 => 68
	i64 9072953647866389919, ; 101: FactPDA.Android => 0x7de99b45aca9259f => 0
	i64 9475595603812259686, ; 102: Xamarin.Android.Support.Design => 0x838013ff707b9766 => 45
	i64 9546090695785886164, ; 103: Xamarin.Forms.DataGrid => 0x847a86e913fab1d4 => 60
	i64 9584643793929893533, ; 104: System.IO.dll => 0x85037ebfbbd7f69d => 89
	i64 9601112791485882581, ; 105: XLabs.Serialization => 0x853e013708f9a0d5 => 73
	i64 9659729154652888475, ; 106: System.Text.RegularExpressions => 0x860e407c9991dd9b => 101
	i64 9662334977499516867, ; 107: System.Numerics.dll => 0x8617827802b0cfc3 => 80
	i64 9709091224615084723, ; 108: XLabs.Platform.Droid => 0x86bd9f071f0b62b3 => 72
	i64 9779207461721759568, ; 109: XLabs.Ioc => 0x87b6b95fbcc65f50 => 70
	i64 9780723996889434231, ; 110: AndHUD => 0x87bc1ca798bbc877 => 6
	i64 9808709177481450983, ; 111: Mono.Android.dll => 0x881f890734e555e7 => 16
	i64 9834056768316610435, ; 112: System.Transactions.dll => 0x8879968718899783 => 81
	i64 9866412715007501892, ; 113: Xamarin.Android.Arch.Lifecycle.Common.dll => 0x88ec8a16fd6b6644 => 38
	i64 9875200773399460291, ; 114: Xamarin.GooglePlayServices.Base.dll => 0x890bc2c8482339c3 => 64
	i64 9983194123973340542, ; 115: XLabs.Platform.Droid.dll => 0x8a8b6e299b32ad7e => 72
	i64 9998632235833408227, ; 116: Mono.Security => 0x8ac2470b209ebae3 => 90
	i64 10038780035334861115, ; 117: System.Net.Http.dll => 0x8b50e941206af13b => 31
	i64 10303118382221642606, ; 118: Plugin.SimpleAudioPlayer.Abstractions.dll => 0x8efc0794931e4b6e => 25
	i64 10360651442923773544, ; 119: System.Text.Encoding => 0x8fc86d98211c1e68 => 99
	i64 10441884746247573260, ; 120: FactPOP.Models.dll => 0x90e906da6da80f0c => 1
	i64 10566960649245365243, ; 121: System.Globalization.dll => 0x92a562b96dcd13fb => 100
	i64 10714184849103829812, ; 122: System.Runtime.Extensions.dll => 0x94b06e5aa4b4bb34 => 98
	i64 10850923258212604222, ; 123: Xamarin.Android.Arch.Lifecycle.Runtime => 0x9696393672c9593e => 39
	i64 11023048688141570732, ; 124: System.Core => 0x98f9bc61168392ac => 28
	i64 11037814507248023548, ; 125: System.Xml => 0x992e31d0412bf7fc => 35
	i64 11376461258732682436, ; 126: Xamarin.Android.Support.Compat => 0x9de14f3d5fc13cc4 => 42
	i64 11395105072750394936, ; 127: Xamarin.Android.Support.v7.CardView => 0x9e238bb09789fe38 => 51
	i64 11446671985764974897, ; 128: Mono.Android.Export => 0x9edabf8623efc131 => 17
	i64 11597940890313164233, ; 129: netstandard => 0xa0f429ca8d1805c9 => 82
	i64 11683710219442713716, ; 130: ZXingNetMobile => 0xa224e08aa87bf474 => 78
	i64 11743665907891708234, ; 131: System.Threading.Tasks => 0xa2f9e1ec30c0214a => 34
	i64 11866610289935986454, ; 132: Xamarin.Android.Support.v7.Palette.dll => 0xa4aeab2fcba12f16 => 53
	i64 12036099219279441448, ; 133: ZXing.Net.Mobile.Forms => 0xa708d0784e81ee28 => 76
	i64 12123043025855404482, ; 134: System.Reflection.Extensions.dll => 0xa83db366c0e359c2 => 4
	i64 12201331334810686224, ; 135: System.Runtime.Serialization.Primitives.dll => 0xa953d6341e3bd310 => 102
	i64 12414299427252656003, ; 136: Xamarin.Android.Support.Compat.dll => 0xac48738e28bad783 => 42
	i64 12550732019250633519, ; 137: System.IO.Compression => 0xae2d28465e8e1b2f => 85
	i64 12559163541709922900, ; 138: Xamarin.Android.Support.v7.CardView.dll => 0xae4b1cb32ba82254 => 51
	i64 12611808154756103261, ; 139: FactPDA.dll => 0xaf0624b24f9cbc5d => 12
	i64 12629983860853673214, ; 140: ZXing.Net.Mobile.Forms.Android.dll => 0xaf46b767a9198cfe => 75
	i64 12708238894395270091, ; 141: System.IO => 0xb05cbbf17d3ba3cb => 89
	i64 12717050818822477433, ; 142: System.Runtime.Serialization.Xml.dll => 0xb07c0a5786811679 => 103
	i64 12952608645614506925, ; 143: Xamarin.Android.Support.Core.Utils => 0xb3c0e8eff48193ad => 44
	i64 12963446364377008305, ; 144: System.Drawing.Common.dll => 0xb3e769c8fd8548b1 => 84
	i64 13025789385424030135, ; 145: FactPOP.Models => 0xb4c4e66eb540c9b7 => 1
	i64 13105697657173684435, ; 146: ExifLib.dll => 0xb5e0ca950d81b0d3 => 11
	i64 13358059602087096138, ; 147: Xamarin.Android.Support.Fragment.dll => 0xb9615c6f1ee5af4a => 46
	i64 13370592475155966277, ; 148: System.Runtime.Serialization => 0xb98de304062ea945 => 33
	i64 13584560804227020431, ; 149: XLabs.Platform => 0xbc860e13cda5768f => 71
	i64 13643785327914841093, ; 150: Plugin.Media.dll => 0xbd587677c60cf405 => 21
	i64 13647894001087880694, ; 151: System.Data.dll => 0xbd670f48cb071df6 => 79
	i64 13908661917369769058, ; 152: FactPDA.Android.dll => 0xc1057e5295d41c62 => 0
	i64 13967638549803255703, ; 153: Xamarin.Forms.Platform.Android => 0xc1d70541e0134797 => 61
	i64 14125464355221830302, ; 154: System.Threading.dll => 0xc407bafdbc707a9e => 94
	i64 14161076099266624234, ; 155: Acr.UserDialogs => 0xc4863faf060fbaea => 5
	i64 14240145736568846764, ; 156: Com.ViewPagerIndicator => 0xc59f291991fab9ac => 10
	i64 14327695147300244862, ; 157: System.Reflection.dll => 0xc6d632d338eb4d7e => 95
	i64 14369828458497533121, ; 158: Xamarin.Android.Support.Vector.Drawable => 0xc76be2d9300b64c1 => 55
	i64 14400856865250966808, ; 159: Xamarin.Android.Support.Core.UI => 0xc7da1f051a877d18 => 43
	i64 14693486184709846151, ; 160: Plugin.SimpleAudioPlayer => 0xcbe9bfd5e7bd7487 => 26
	i64 14789919016435397935, ; 161: Xamarin.Firebase.Common.dll => 0xcd4058fc2f6d352f => 56
	i64 14954388675289411854, ; 162: ZXing.Net.Mobile.Forms.dll => 0xcf88a944b7bff10e => 76
	i64 14987728460634540364, ; 163: System.IO.Compression.dll => 0xcfff1ba06622494c => 85
	i64 15076659072870671916, ; 164: System.ObjectModel.dll => 0xd13b0d8c1620662c => 92
	i64 15133485256822086103, ; 165: System.Linq.dll => 0xd204f0a9127dd9d7 => 96
	i64 15136253973786843953, ; 166: System.IdentityModel => 0xd20ec6cb39a8db31 => 30
	i64 15188640517174936311, ; 167: Xamarin.Android.Arch.Core.Common => 0xd2c8e413d75142f7 => 37
	i64 15246441518555807158, ; 168: Xamarin.Android.Arch.Core.Common.dll => 0xd3963dc832493db6 => 37
	i64 15406949360826139137, ; 169: Com.Android.DeskClock.dll => 0xd5d07ad06c794201 => 9
	i64 15418891414777631748, ; 170: Xamarin.Android.Support.Transition => 0xd5fae80c88241404 => 48
	i64 15457813392950723921, ; 171: Xamarin.Android.Support.Media.Compat => 0xd6852f61c31a8551 => 47
	i64 15526743539506359484, ; 172: System.Text.Encoding.dll => 0xd77a12fc26de2cbc => 99
	i64 15609085926864131306, ; 173: System.dll => 0xd89e9cf3334914ea => 29
	i64 15810740023422282496, ; 174: Xamarin.Forms.Xaml => 0xdb6b08484c22eb00 => 63
	i64 15817206913877585035, ; 175: System.Threading.Tasks.dll => 0xdb8201e29086ac8b => 34
	i64 15851975962649584118, ; 176: zxing.portable.dll => 0xdbfd882691c261f6 => 77
	i64 15930129725311349754, ; 177: Xamarin.GooglePlayServices.Tasks.dll => 0xdd1330956f12f3fa => 66
	i64 16107354805249926211, ; 178: ZXingNetMobile.dll => 0xdf88d1dade1a6443 => 78
	i64 16119456071779071829, ; 179: FastAndroidCamera.dll => 0xdfb3cfe48ae7b755 => 13
	i64 16154507427712707110, ; 180: System => 0xe03056ea4e39aa26 => 29
	i64 16381405407414385978, ; 181: Plugin.Settings => 0xe356716cf698fd3a => 24
	i64 16496768397145114574, ; 182: Mono.Android.Export.dll => 0xe4f04b741db987ce => 17
	i64 16526376532108668976, ; 183: ZXing.Net.Mobile.Forms.Android => 0xe5597be53cb07030 => 75
	i64 16565028646146589191, ; 184: System.ComponentModel.Composition.dll => 0xe5e2cdc9d3bcc207 => 87
	i64 16822611501064131242, ; 185: System.Data.DataSetExtensions => 0xe975ec07bb5412aa => 83
	i64 16833383113903931215, ; 186: mscorlib => 0xe99c30c1484d7f4f => 18
	i64 16890310621557459193, ; 187: System.Text.RegularExpressions.dll => 0xea66700587f088f9 => 101
	i64 16895806301542741427, ; 188: Plugin.Permissions => 0xea79f6503d42f5b3 => 22
	i64 16932527889823454152, ; 189: Xamarin.Android.Support.Core.Utils.dll => 0xeafc6c67465253c8 => 44
	i64 16973888863008331153, ; 190: Plugin.Settings.dll => 0xeb8f5dfd48921591 => 24
	i64 17009591894298689098, ; 191: Xamarin.Android.Support.Animated.Vector.Drawable => 0xec0e35b50a097e4a => 40
	i64 17391628571487352960, ; 192: Plugin.Settings.Abstractions.dll => 0xf15b7a0a7d09b880 => 23
	i64 17428701562824544279, ; 193: Xamarin.Android.Support.Core.UI.dll => 0xf1df2fbaec73d017 => 43
	i64 17538296339112537137, ; 194: XLabs.Forms => 0xf3648b993a562c31 => 68
	i64 17627500474728259406, ; 195: System.Globalization => 0xf4a176498a351f4e => 100
	i64 17685921127322830888, ; 196: System.Diagnostics.Debug.dll => 0xf571038fafa74828 => 97
	i64 17760961058993581169, ; 197: Xamarin.Android.Arch.Lifecycle.Common => 0xf67b9bfb46dbac71 => 38
	i64 17882897186074144999, ; 198: FormsViewGroup => 0xf82cd03e3ac830e7 => 14
	i64 17892495832318972303, ; 199: Xamarin.Forms.Xaml.dll => 0xf84eea293687918f => 63
	i64 17928294245072900555, ; 200: System.IO.Compression.FileSystem.dll => 0xf8ce18a0b24011cb => 86
	i64 17936749993673010118, ; 201: Xamarin.Android.Support.Design.dll => 0xf8ec231615deabc6 => 45
	i64 17986907704309214542, ; 202: Xamarin.GooglePlayServices.Basement.dll => 0xf99e554223166d4e => 65
	i64 18025913125965088385, ; 203: System.Threading => 0xfa28e87b91334681 => 94
	i64 18090425465832348288, ; 204: Xamarin.Android.Support.v7.RecyclerView => 0xfb0e1a1d2e9e1a80 => 54
	i64 18129453464017766560, ; 205: System.ServiceModel.Internals.dll => 0xfb98c1df1ec108a0 => 91
	i64 18337470502355292274, ; 206: Xamarin.Firebase.Messaging => 0xfe7bc8440c175072 => 58
	i64 18398561365902157495 ; 207: XLabs.Forms.Droid => 0xff54d21520d2e6b7 => 69
], align 16
@assembly_image_cache_indices = local_unnamed_addr constant [208 x i32] [
	i32 12, i32 16, i32 93, i32 64, i32 84, i32 3, i32 81, i32 62, ; 0..7
	i32 90, i32 8, i32 46, i32 22, i32 33, i32 67, i32 25, i32 19, ; 8..15
	i32 50, i32 30, i32 7, i32 8, i32 54, i32 49, i32 19, i32 88, ; 16..23
	i32 9, i32 5, i32 32, i32 35, i32 18, i32 7, i32 20, i32 59, ; 24..31
	i32 47, i32 103, i32 67, i32 56, i32 65, i32 73, i32 80, i32 32, ; 32..39
	i32 20, i32 82, i32 71, i32 102, i32 3, i32 93, i32 66, i32 77, ; 40..47
	i32 48, i32 74, i32 91, i32 70, i32 23, i32 2, i32 2, i32 61, ; 48..55
	i32 21, i32 13, i32 40, i32 97, i32 28, i32 10, i32 41, i32 74, ; 56..63
	i32 62, i32 14, i32 57, i32 55, i32 53, i32 69, i32 49, i32 88, ; 64..71
	i32 36, i32 52, i32 96, i32 95, i32 36, i32 92, i32 59, i32 31, ; 72..79
	i32 60, i32 79, i32 6, i32 50, i32 52, i32 87, i32 27, i32 41, ; 80..87
	i32 83, i32 4, i32 15, i32 27, i32 98, i32 39, i32 57, i32 58, ; 88..95
	i32 26, i32 15, i32 11, i32 86, i32 68, i32 0, i32 45, i32 60, ; 96..103
	i32 89, i32 73, i32 101, i32 80, i32 72, i32 70, i32 6, i32 16, ; 104..111
	i32 81, i32 38, i32 64, i32 72, i32 90, i32 31, i32 25, i32 99, ; 112..119
	i32 1, i32 100, i32 98, i32 39, i32 28, i32 35, i32 42, i32 51, ; 120..127
	i32 17, i32 82, i32 78, i32 34, i32 53, i32 76, i32 4, i32 102, ; 128..135
	i32 42, i32 85, i32 51, i32 12, i32 75, i32 89, i32 103, i32 44, ; 136..143
	i32 84, i32 1, i32 11, i32 46, i32 33, i32 71, i32 21, i32 79, ; 144..151
	i32 0, i32 61, i32 94, i32 5, i32 10, i32 95, i32 55, i32 43, ; 152..159
	i32 26, i32 56, i32 76, i32 85, i32 92, i32 96, i32 30, i32 37, ; 160..167
	i32 37, i32 9, i32 48, i32 47, i32 99, i32 29, i32 63, i32 34, ; 168..175
	i32 77, i32 66, i32 78, i32 13, i32 29, i32 24, i32 17, i32 75, ; 176..183
	i32 87, i32 83, i32 18, i32 101, i32 22, i32 44, i32 24, i32 40, ; 184..191
	i32 23, i32 43, i32 68, i32 100, i32 97, i32 38, i32 14, i32 63, ; 192..199
	i32 86, i32 45, i32 65, i32 94, i32 54, i32 91, i32 58, i32 69 ; 208..207
], align 16

@marshal_methods_number_of_classes = local_unnamed_addr constant i32 0, align 4

; marshal_methods_class_cache
@marshal_methods_class_cache = global [0 x %struct.MarshalMethodsManagedClass] [
], align 8; end of 'marshal_methods_class_cache' array


@get_function_pointer = internal unnamed_addr global void (i32, i32, i32, i8**)* null, align 8

; Function attributes: "frame-pointer"="none" "min-legal-vector-width"="0" mustprogress nofree norecurse nosync "no-trapping-math"="true" nounwind sspstrong "stack-protector-buffer-size"="8" "target-cpu"="x86-64" "target-features"="+cx16,+cx8,+fxsr,+mmx,+popcnt,+sse,+sse2,+sse3,+sse4.1,+sse4.2,+ssse3,+x87" "tune-cpu"="generic" uwtable willreturn writeonly
define void @xamarin_app_init (void (i32, i32, i32, i8**)* %fn) local_unnamed_addr #0
{
	store void (i32, i32, i32, i8**)* %fn, void (i32, i32, i32, i8**)** @get_function_pointer, align 8
	ret void
}

; Names of classes in which marshal methods reside
@mm_class_names = local_unnamed_addr constant [0 x i8*] zeroinitializer, align 8
@__MarshalMethodName_name.0 = internal constant [1 x i8] c"\00", align 1

; mm_method_names
@mm_method_names = local_unnamed_addr constant [1 x %struct.MarshalMethodName] [
	; 0
	%struct.MarshalMethodName {
		i64 0, ; id 0x0; name: 
		i8* getelementptr inbounds ([1 x i8], [1 x i8]* @__MarshalMethodName_name.0, i32 0, i32 0); name
	}
], align 16; end of 'mm_method_names' array


attributes #0 = { "min-legal-vector-width"="0" mustprogress nofree norecurse nosync "no-trapping-math"="true" nounwind sspstrong "stack-protector-buffer-size"="8" uwtable willreturn writeonly "frame-pointer"="none" "target-cpu"="x86-64" "target-features"="+cx16,+cx8,+fxsr,+mmx,+popcnt,+sse,+sse2,+sse3,+sse4.1,+sse4.2,+ssse3,+x87" "tune-cpu"="generic" }
attributes #1 = { "min-legal-vector-width"="0" mustprogress "no-trapping-math"="true" nounwind sspstrong "stack-protector-buffer-size"="8" uwtable "frame-pointer"="none" "target-cpu"="x86-64" "target-features"="+cx16,+cx8,+fxsr,+mmx,+popcnt,+sse,+sse2,+sse3,+sse4.1,+sse4.2,+ssse3,+x87" "tune-cpu"="generic" }
attributes #2 = { nounwind }

!llvm.module.flags = !{!0, !1}
!llvm.ident = !{!2}
!0 = !{i32 1, !"wchar_size", i32 4}
!1 = !{i32 7, !"PIC Level", i32 2}
!2 = !{!"Xamarin.Android remotes/origin/d17-5 @ 45b0e144f73b2c8747d8b5ec8cbd3b55beca67f0"}
!llvm.linker.options = !{}
