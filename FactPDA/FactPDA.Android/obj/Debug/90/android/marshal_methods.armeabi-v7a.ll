; ModuleID = 'obj\Debug\90\android\marshal_methods.armeabi-v7a.ll'
source_filename = "obj\Debug\90\android\marshal_methods.armeabi-v7a.ll"
target datalayout = "e-m:e-p:32:32-Fi8-i64:64-v128:64:128-a:0:32-n32-S64"
target triple = "armv7-unknown-linux-android"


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
@assembly_image_cache = local_unnamed_addr global [0 x %struct.MonoImage*] zeroinitializer, align 4
; Each entry maps hash of an assembly name to an index into the `assembly_image_cache` array
@assembly_image_cache_hashes = local_unnamed_addr constant [208 x i32] [
	i32 39109920, ; 0: Newtonsoft.Json.dll => 0x254c520 => 19
	i32 39852199, ; 1: Plugin.Permissions => 0x26018a7 => 22
	i32 42360586, ; 2: FactPDA.dll => 0x2865f0a => 12
	i32 57263871, ; 3: Xamarin.Forms.Core.dll => 0x369c6ff => 59
	i32 60076830, ; 4: XLabs.Platform.Droid => 0x394b31e => 72
	i32 88799905, ; 5: Acr.UserDialogs => 0x54afaa1 => 5
	i32 89217283, ; 6: XLabs.Core.dll => 0x5515903 => 67
	i32 97056434, ; 7: CarouselView.FormsPlugin.Android => 0x5c8f6b2 => 8
	i32 99966887, ; 8: Xamarin.Firebase.Iid.dll => 0x5f55fa7 => 57
	i32 102832730, ; 9: Plugin.SimpleAudioPlayer => 0x6211a5a => 26
	i32 160529393, ; 10: Xamarin.Android.Arch.Core.Common => 0x9917bf1 => 37
	i32 166922606, ; 11: Xamarin.Android.Support.Compat.dll => 0x9f3096e => 42
	i32 172012715, ; 12: FastAndroidCamera.dll => 0xa40b4ab => 13
	i32 177794437, ; 13: Xamarin.Forms.DataGrid => 0xa98ed85 => 60
	i32 205061960, ; 14: System.ComponentModel => 0xc38ff48 => 3
	i32 219077450, ; 15: FactPOP.Models => 0xd0edb4a => 1
	i32 219130465, ; 16: Xamarin.Android.Support.v4 => 0xd0faa61 => 49
	i32 220171995, ; 17: System.Diagnostics.Debug => 0xd1f8edb => 97
	i32 231814094, ; 18: System.Globalization => 0xdd133ce => 100
	i32 232815796, ; 19: System.Web.Services => 0xde07cb4 => 88
	i32 293914992, ; 20: Xamarin.Android.Support.Transition => 0x1184c970 => 48
	i32 321597661, ; 21: System.Numerics => 0x132b30dd => 80
	i32 331266987, ; 22: Xamarin.Android.Support.v7.MediaRouter.dll => 0x13bebbab => 52
	i32 334355562, ; 23: ZXing.Net.Mobile.Forms.dll => 0x13eddc6a => 76
	i32 388313361, ; 24: Xamarin.Android.Support.Animated.Vector.Drawable => 0x17253111 => 40
	i32 389971796, ; 25: Xamarin.Android.Support.Core.UI => 0x173e7f54 => 43
	i32 416859308, ; 26: XLabs.Forms.dll => 0x18d8c4ac => 68
	i32 442565967, ; 27: System.Collections => 0x1a61054f => 27
	i32 459347974, ; 28: System.Runtime.Serialization.Primitives.dll => 0x1b611806 => 102
	i32 464011637, ; 29: CarouselView.FormsPlugin.Abstractions => 0x1ba84175 => 7
	i32 465846621, ; 30: mscorlib => 0x1bc4415d => 18
	i32 469710990, ; 31: System.dll => 0x1bff388e => 29
	i32 484808150, ; 32: Com.Android.DeskClock.dll => 0x1ce595d6 => 9
	i32 498788369, ; 33: System.ObjectModel => 0x1dbae811 => 92
	i32 514659665, ; 34: Xamarin.Android.Support.Compat => 0x1ead1551 => 42
	i32 526420162, ; 35: System.Transactions.dll => 0x1f6088c2 => 81
	i32 539750087, ; 36: Xamarin.Android.Support.Design => 0x202beec7 => 45
	i32 545304856, ; 37: System.Runtime.Extensions => 0x2080b118 => 98
	i32 546455878, ; 38: System.Runtime.Serialization.Xml => 0x20924146 => 103
	i32 571524804, ; 39: Xamarin.Android.Support.v7.RecyclerView => 0x2210c6c4 => 54
	i32 605376203, ; 40: System.IO.Compression.FileSystem => 0x24154ecb => 86
	i32 690569205, ; 41: System.Xml.Linq.dll => 0x29293ff5 => 36
	i32 691439157, ; 42: Acr.UserDialogs.dll => 0x29368635 => 5
	i32 692692150, ; 43: Xamarin.Android.Support.Annotations => 0x2949a4b6 => 41
	i32 707035247, ; 44: FactPOP.Models.dll => 0x2a24806f => 1
	i32 775507847, ; 45: System.IO.Compression => 0x2e394f87 => 85
	i32 809851609, ; 46: System.Drawing.Common.dll => 0x30455ad9 => 84
	i32 823373768, ; 47: FactPDA.Android => 0x3113afc8 => 0
	i32 877678880, ; 48: System.Globalization.dll => 0x34505120 => 100
	i32 882883187, ; 49: Xamarin.Android.Support.v4.dll => 0x349fba73 => 49
	i32 913382283, ; 50: Plugin.Settings => 0x36711b8b => 24
	i32 954320159, ; 51: ZXing.Net.Mobile.Forms => 0x38e1c51f => 76
	i32 955402788, ; 52: Newtonsoft.Json => 0x38f24a24 => 19
	i32 957807352, ; 53: Plugin.CurrentActivity => 0x3916faf8 => 20
	i32 958213972, ; 54: Xamarin.Android.Support.Media.Compat => 0x391d2f54 => 47
	i32 974778368, ; 55: FormsViewGroup.dll => 0x3a19f000 => 14
	i32 992768348, ; 56: System.Collections.dll => 0x3b2c715c => 27
	i32 996170219, ; 57: Plugin.SimpleAudioPlayer.Abstractions => 0x3b6059eb => 25
	i32 1042160112, ; 58: Xamarin.Forms.Platform.dll => 0x3e1e19f0 => 62
	i32 1044663988, ; 59: System.Linq.Expressions.dll => 0x3e444eb4 => 93
	i32 1052823365, ; 60: Com.ViewPagerIndicator => 0x3ec0cf45 => 10
	i32 1098259244, ; 61: System => 0x41761b2c => 29
	i32 1104002344, ; 62: Plugin.Media => 0x41cdbd28 => 21
	i32 1134191450, ; 63: ZXingNetMobile.dll => 0x439a635a => 78
	i32 1134910725, ; 64: Xamarin.Forms.DataGrid.dll => 0x43a55d05 => 60
	i32 1137654822, ; 65: Plugin.Permissions.dll => 0x43cf3c26 => 22
	i32 1219235520, ; 66: XLabs.Ioc.dll => 0x48ac0ec0 => 70
	i32 1324164729, ; 67: System.Linq => 0x4eed2679 => 96
	i32 1333047053, ; 68: Xamarin.Firebase.Common => 0x4f74af0d => 56
	i32 1359785034, ; 69: Xamarin.Android.Support.Design.dll => 0x510cac4a => 45
	i32 1364015309, ; 70: System.IO => 0x514d38cd => 89
	i32 1365406463, ; 71: System.ServiceModel.Internals.dll => 0x516272ff => 91
	i32 1379779777, ; 72: System.Resources.ResourceManager => 0x523dc4c1 => 2
	i32 1395363092, ; 73: Plugin.Settings.dll => 0x532b8d14 => 24
	i32 1430110960, ; 74: XLabs.Forms => 0x553dc2f0 => 68
	i32 1445445088, ; 75: Xamarin.Android.Support.Fragment => 0x5627bde0 => 46
	i32 1457743152, ; 76: System.Runtime.Extensions.dll => 0x56e36530 => 98
	i32 1460219004, ; 77: Xamarin.Forms.Xaml => 0x57092c7c => 63
	i32 1462112819, ; 78: System.IO.Compression.dll => 0x57261233 => 85
	i32 1543031311, ; 79: System.Text.RegularExpressions.dll => 0x5bf8ca0f => 101
	i32 1550322496, ; 80: System.Reflection.Extensions.dll => 0x5c680b40 => 4
	i32 1565248321, ; 81: Plugin.Settings.Abstractions => 0x5d4bcb41 => 23
	i32 1571005899, ; 82: zxing.portable => 0x5da3a5cb => 77
	i32 1574652163, ; 83: Xamarin.Android.Support.Core.Utils.dll => 0x5ddb4903 => 44
	i32 1587447679, ; 84: Xamarin.Android.Arch.Core.Common.dll => 0x5e9e877f => 37
	i32 1592978981, ; 85: System.Runtime.Serialization.dll => 0x5ef2ee25 => 33
	i32 1626988262, ; 86: Plugin.SimpleAudioPlayer.Abstractions.dll => 0x60f9dee6 => 25
	i32 1636319766, ; 87: ExifLib.dll => 0x61884216 => 11
	i32 1639515021, ; 88: System.Net.Http.dll => 0x61b9038d => 31
	i32 1639986890, ; 89: System.Text.RegularExpressions => 0x61c036ca => 101
	i32 1657153582, ; 90: System.Runtime => 0x62c6282e => 32
	i32 1662014763, ; 91: Xamarin.Android.Support.Vector.Drawable => 0x6310552b => 55
	i32 1700720141, ; 92: FactPDA => 0x655eee0d => 12
	i32 1701541528, ; 93: System.Diagnostics.Debug.dll => 0x656b7698 => 97
	i32 1726116996, ; 94: System.Reflection.dll => 0x66e27484 => 95
	i32 1746316138, ; 95: Mono.Android.Export => 0x6816ab6a => 17
	i32 1765942094, ; 96: System.Reflection.Extensions => 0x6942234e => 4
	i32 1776026572, ; 97: System.Core.dll => 0x69dc03cc => 28
	i32 1858542181, ; 98: System.Linq.Expressions => 0x6ec71a65 => 93
	i32 1877418711, ; 99: Xamarin.Android.Support.v7.RecyclerView.dll => 0x6fe722d7 => 54
	i32 1878053835, ; 100: Xamarin.Forms.Xaml.dll => 0x6ff0d3cb => 63
	i32 1900610850, ; 101: System.Resources.ResourceManager.dll => 0x71490522 => 2
	i32 1904184254, ; 102: FastAndroidCamera => 0x717f8bbe => 13
	i32 1908813208, ; 103: Xamarin.GooglePlayServices.Basement => 0x71c62d98 => 65
	i32 1914624963, ; 104: System.IdentityModel.dll => 0x721edbc3 => 30
	i32 1933215285, ; 105: Xamarin.Firebase.Messaging.dll => 0x733a8635 => 58
	i32 1988461382, ; 106: XLabs.Forms.Droid.dll => 0x76858346 => 69
	i32 2048185678, ; 107: Plugin.Media.dll => 0x7a14d54e => 21
	i32 2079903147, ; 108: System.Runtime.dll => 0x7bf8cdab => 32
	i32 2126786730, ; 109: Xamarin.Forms.Platform.Android => 0x7ec430aa => 61
	i32 2129483829, ; 110: Xamarin.GooglePlayServices.Base.dll => 0x7eed5835 => 64
	i32 2166116741, ; 111: Xamarin.Android.Support.Core.Utils => 0x811c5185 => 44
	i32 2193016926, ; 112: System.ObjectModel.dll => 0x82b6c85e => 92
	i32 2201231467, ; 113: System.Net.Http => 0x8334206b => 31
	i32 2287417322, ; 114: Plugin.SimpleAudioPlayer.dll => 0x885737ea => 26
	i32 2329204181, ; 115: zxing.portable.dll => 0x8ad4d5d5 => 77
	i32 2330457430, ; 116: Xamarin.Android.Support.Core.UI.dll => 0x8ae7f556 => 43
	i32 2341995103, ; 117: ZXingNetMobile => 0x8b98025f => 78
	i32 2373288475, ; 118: Xamarin.Android.Support.Fragment.dll => 0x8d75821b => 46
	i32 2410286270, ; 119: XLabs.Serialization => 0x8faa0cbe => 73
	i32 2431243866, ; 120: ZXing.Net.Mobile.Core.dll => 0x90e9d65a => 74
	i32 2454642406, ; 121: System.Text.Encoding.dll => 0x924edee6 => 99
	i32 2471841756, ; 122: netstandard.dll => 0x93554fdc => 82
	i32 2475788418, ; 123: Java.Interop.dll => 0x93918882 => 15
	i32 2482213323, ; 124: ZXing.Net.Mobile.Forms.Android => 0x93f391cb => 75
	i32 2483742551, ; 125: Xamarin.Firebase.Messaging => 0x940ae757 => 58
	i32 2501346920, ; 126: System.Data.DataSetExtensions => 0x95178668 => 83
	i32 2524012078, ; 127: FactPDA.Android.dll => 0x96715e2e => 0
	i32 2563143864, ; 128: AndHUD.dll => 0x98c678b8 => 6
	i32 2614234196, ; 129: XLabs.Core => 0x9bd20c54 => 67
	i32 2686887180, ; 130: System.Runtime.Serialization.Xml.dll => 0xa026a50c => 103
	i32 2693849962, ; 131: System.IO.dll => 0xa090e36a => 89
	i32 2715334215, ; 132: System.Threading.Tasks.dll => 0xa1d8b647 => 34
	i32 2744603572, ; 133: XLabs.Platform.dll => 0xa39753b4 => 71
	i32 2754271178, ; 134: Xamarin.Android.Support.v7.Palette => 0xa42ad7ca => 53
	i32 2766581644, ; 135: Xamarin.Forms.Core => 0xa4e6af8c => 59
	i32 2806986428, ; 136: Plugin.CurrentActivity.dll => 0xa74f36bc => 20
	i32 2819470561, ; 137: System.Xml.dll => 0xa80db4e1 => 35
	i32 2847418871, ; 138: Xamarin.GooglePlayServices.Base => 0xa9b829f7 => 64
	i32 2861098320, ; 139: Mono.Android.Export.dll => 0xaa88e550 => 17
	i32 2870995654, ; 140: Xamarin.Firebase.Iid => 0xab1feac6 => 57
	i32 2901442782, ; 141: System.Reflection => 0xacf080de => 95
	i32 2903344695, ; 142: System.ComponentModel.Composition => 0xad0d8637 => 87
	i32 2905242038, ; 143: mscorlib.dll => 0xad2a79b6 => 18
	i32 2922925221, ; 144: Xamarin.Android.Support.Vector.Drawable.dll => 0xae384ca5 => 55
	i32 2959614098, ; 145: System.ComponentModel.dll => 0xb0682092 => 3
	i32 3044182254, ; 146: FormsViewGroup => 0xb57288ee => 14
	i32 3058099980, ; 147: Xamarin.GooglePlayServices.Tasks => 0xb646e70c => 66
	i32 3068715062, ; 148: Xamarin.Android.Arch.Lifecycle.Common => 0xb6e8e036 => 38
	i32 3071899978, ; 149: Xamarin.Firebase.Common.dll => 0xb719794a => 56
	i32 3075834255, ; 150: System.Threading.Tasks => 0xb755818f => 34
	i32 3092211740, ; 151: Xamarin.Android.Support.Media.Compat.dll => 0xb84f681c => 47
	i32 3111772706, ; 152: System.Runtime.Serialization => 0xb979e222 => 33
	i32 3194035187, ; 153: Xamarin.Android.Support.v7.MediaRouter => 0xbe611bf3 => 52
	i32 3204380047, ; 154: System.Data.dll => 0xbefef58f => 79
	i32 3220365878, ; 155: System.Threading => 0xbff2e236 => 94
	i32 3230466174, ; 156: Xamarin.GooglePlayServices.Basement.dll => 0xc08d007e => 65
	i32 3247949154, ; 157: Mono.Security => 0xc197c562 => 90
	i32 3253402803, ; 158: System.IdentityModel => 0xc1eafcb3 => 30
	i32 3268915939, ; 159: ExifLib => 0xc2d7b2e3 => 11
	i32 3299363146, ; 160: System.Text.Encoding => 0xc4a8494a => 99
	i32 3317144872, ; 161: System.Data => 0xc5b79d28 => 79
	i32 3366347497, ; 162: Java.Interop => 0xc8a662e9 => 15
	i32 3404865022, ; 163: System.ServiceModel.Internals => 0xcaf21dfe => 91
	i32 3429136800, ; 164: System.Xml => 0xcc6479a0 => 35
	i32 3430777524, ; 165: netstandard => 0xcc7d82b4 => 82
	i32 3439690031, ; 166: Xamarin.Android.Support.Annotations.dll => 0xcd05812f => 41
	i32 3442543374, ; 167: AndHUD => 0xcd310b0e => 6
	i32 3476120550, ; 168: Mono.Android => 0xcf3163e6 => 16
	i32 3486231360, ; 169: Plugin.Settings.Abstractions.dll => 0xcfcbab40 => 23
	i32 3486566296, ; 170: System.Transactions => 0xcfd0c798 => 81
	i32 3498942916, ; 171: Xamarin.Android.Support.v7.CardView.dll => 0xd08da1c4 => 51
	i32 3509114376, ; 172: System.Xml.Linq => 0xd128d608 => 36
	i32 3536029504, ; 173: Xamarin.Forms.Platform.Android.dll => 0xd2c38740 => 61
	i32 3567349600, ; 174: System.ComponentModel.Composition.dll => 0xd4a16f60 => 87
	i32 3607250274, ; 175: Com.ViewPagerIndicator.dll => 0xd7024562 => 10
	i32 3608519521, ; 176: System.Linq.dll => 0xd715a361 => 96
	i32 3632359727, ; 177: Xamarin.Forms.Platform => 0xd881692f => 62
	i32 3640246066, ; 178: CarouselView.FormsPlugin.Android.dll => 0xd8f9bf32 => 8
	i32 3658720537, ; 179: CarouselView.FormsPlugin.Abstractions.dll => 0xda13a519 => 7
	i32 3672681054, ; 180: Mono.Android.dll => 0xdae8aa5e => 16
	i32 3676310014, ; 181: System.Web.Services.dll => 0xdb2009fe => 88
	i32 3678221644, ; 182: Xamarin.Android.Support.v7.AppCompat => 0xdb3d354c => 50
	i32 3681174138, ; 183: Xamarin.Android.Arch.Lifecycle.Common.dll => 0xdb6a427a => 38
	i32 3689375977, ; 184: System.Drawing.Common => 0xdbe768e9 => 84
	i32 3718463572, ; 185: Xamarin.Android.Support.Animated.Vector.Drawable.dll => 0xdda34054 => 40
	i32 3770675850, ; 186: XLabs.Serialization.dll => 0xe0bff28a => 73
	i32 3789524022, ; 187: Xamarin.Android.Support.v7.Palette.dll => 0xe1df8c36 => 53
	i32 3829621856, ; 188: System.Numerics.dll => 0xe4436460 => 80
	i32 3847036339, ; 189: ZXing.Net.Mobile.Forms.Android.dll => 0xe54d1db3 => 75
	i32 3862817207, ; 190: Xamarin.Android.Arch.Lifecycle.Runtime.dll => 0xe63de9b7 => 39
	i32 3874897629, ; 191: Xamarin.Android.Arch.Lifecycle.Runtime => 0xe6f63edd => 39
	i32 3883175360, ; 192: Xamarin.Android.Support.v7.AppCompat.dll => 0xe7748dc0 => 50
	i32 3920810846, ; 193: System.IO.Compression.FileSystem.dll => 0xe9b2d35e => 86
	i32 3929156617, ; 194: Com.Android.DeskClock => 0xea322c09 => 9
	i32 3945713374, ; 195: System.Data.DataSetExtensions.dll => 0xeb2ecede => 83
	i32 3970018735, ; 196: Xamarin.GooglePlayServices.Tasks.dll => 0xeca1adaf => 66
	i32 4073602200, ; 197: System.Threading.dll => 0xf2ce3c98 => 94
	i32 4074728431, ; 198: XLabs.Platform => 0xf2df6bef => 71
	i32 4105002889, ; 199: Mono.Security.dll => 0xf4ad5f89 => 90
	i32 4124256450, ; 200: XLabs.Ioc => 0xf5d328c2 => 70
	i32 4151237749, ; 201: System.Core => 0xf76edc75 => 28
	i32 4163576315, ; 202: XLabs.Platform.Droid.dll => 0xf82b21fb => 72
	i32 4181436372, ; 203: System.Runtime.Serialization.Primitives => 0xf93ba7d4 => 102
	i32 4186595366, ; 204: ZXing.Net.Mobile.Core => 0xf98a6026 => 74
	i32 4213894455, ; 205: XLabs.Forms.Droid => 0xfb2aed37 => 69
	i32 4216993138, ; 206: Xamarin.Android.Support.Transition.dll => 0xfb5a3572 => 48
	i32 4219003402 ; 207: Xamarin.Android.Support.v7.CardView => 0xfb78e20a => 51
], align 4
@assembly_image_cache_indices = local_unnamed_addr constant [208 x i32] [
	i32 19, i32 22, i32 12, i32 59, i32 72, i32 5, i32 67, i32 8, ; 0..7
	i32 57, i32 26, i32 37, i32 42, i32 13, i32 60, i32 3, i32 1, ; 8..15
	i32 49, i32 97, i32 100, i32 88, i32 48, i32 80, i32 52, i32 76, ; 16..23
	i32 40, i32 43, i32 68, i32 27, i32 102, i32 7, i32 18, i32 29, ; 24..31
	i32 9, i32 92, i32 42, i32 81, i32 45, i32 98, i32 103, i32 54, ; 32..39
	i32 86, i32 36, i32 5, i32 41, i32 1, i32 85, i32 84, i32 0, ; 40..47
	i32 100, i32 49, i32 24, i32 76, i32 19, i32 20, i32 47, i32 14, ; 48..55
	i32 27, i32 25, i32 62, i32 93, i32 10, i32 29, i32 21, i32 78, ; 56..63
	i32 60, i32 22, i32 70, i32 96, i32 56, i32 45, i32 89, i32 91, ; 64..71
	i32 2, i32 24, i32 68, i32 46, i32 98, i32 63, i32 85, i32 101, ; 72..79
	i32 4, i32 23, i32 77, i32 44, i32 37, i32 33, i32 25, i32 11, ; 80..87
	i32 31, i32 101, i32 32, i32 55, i32 12, i32 97, i32 95, i32 17, ; 88..95
	i32 4, i32 28, i32 93, i32 54, i32 63, i32 2, i32 13, i32 65, ; 96..103
	i32 30, i32 58, i32 69, i32 21, i32 32, i32 61, i32 64, i32 44, ; 104..111
	i32 92, i32 31, i32 26, i32 77, i32 43, i32 78, i32 46, i32 73, ; 112..119
	i32 74, i32 99, i32 82, i32 15, i32 75, i32 58, i32 83, i32 0, ; 120..127
	i32 6, i32 67, i32 103, i32 89, i32 34, i32 71, i32 53, i32 59, ; 128..135
	i32 20, i32 35, i32 64, i32 17, i32 57, i32 95, i32 87, i32 18, ; 136..143
	i32 55, i32 3, i32 14, i32 66, i32 38, i32 56, i32 34, i32 47, ; 144..151
	i32 33, i32 52, i32 79, i32 94, i32 65, i32 90, i32 30, i32 11, ; 152..159
	i32 99, i32 79, i32 15, i32 91, i32 35, i32 82, i32 41, i32 6, ; 160..167
	i32 16, i32 23, i32 81, i32 51, i32 36, i32 61, i32 87, i32 10, ; 168..175
	i32 96, i32 62, i32 8, i32 7, i32 16, i32 88, i32 50, i32 38, ; 176..183
	i32 84, i32 40, i32 73, i32 53, i32 80, i32 75, i32 39, i32 39, ; 184..191
	i32 50, i32 86, i32 9, i32 83, i32 66, i32 94, i32 71, i32 90, ; 192..199
	i32 70, i32 28, i32 72, i32 102, i32 74, i32 69, i32 48, i32 51 ; 208..207
], align 4

@marshal_methods_number_of_classes = local_unnamed_addr constant i32 0, align 4

; marshal_methods_class_cache
@marshal_methods_class_cache = global [0 x %struct.MarshalMethodsManagedClass] [
], align 4; end of 'marshal_methods_class_cache' array


@get_function_pointer = internal unnamed_addr global void (i32, i32, i32, i8**)* null, align 4

; Function attributes: "frame-pointer"="all" "min-legal-vector-width"="0" mustprogress nofree norecurse nosync "no-trapping-math"="true" nounwind sspstrong "stack-protector-buffer-size"="8" "target-cpu"="generic" "target-features"="+armv7-a,+d32,+dsp,+fp64,+neon,+thumb-mode,+vfp2,+vfp2sp,+vfp3,+vfp3d16,+vfp3d16sp,+vfp3sp,-aes,-fp-armv8,-fp-armv8d16,-fp-armv8d16sp,-fp-armv8sp,-fp16,-fp16fml,-fullfp16,-sha2,-vfp4,-vfp4d16,-vfp4d16sp,-vfp4sp" uwtable willreturn writeonly
define void @xamarin_app_init (void (i32, i32, i32, i8**)* %fn) local_unnamed_addr #0
{
	store void (i32, i32, i32, i8**)* %fn, void (i32, i32, i32, i8**)** @get_function_pointer, align 4
	ret void
}

; Names of classes in which marshal methods reside
@mm_class_names = local_unnamed_addr constant [0 x i8*] zeroinitializer, align 4
@__MarshalMethodName_name.0 = internal constant [1 x i8] c"\00", align 1

; mm_method_names
@mm_method_names = local_unnamed_addr constant [1 x %struct.MarshalMethodName] [
	; 0
	%struct.MarshalMethodName {
		i64 0, ; id 0x0; name: 
		i8* getelementptr inbounds ([1 x i8], [1 x i8]* @__MarshalMethodName_name.0, i32 0, i32 0); name
	}
], align 8; end of 'mm_method_names' array


attributes #0 = { "min-legal-vector-width"="0" mustprogress nofree norecurse nosync "no-trapping-math"="true" nounwind sspstrong "stack-protector-buffer-size"="8" uwtable willreturn writeonly "frame-pointer"="all" "target-cpu"="generic" "target-features"="+armv7-a,+d32,+dsp,+fp64,+neon,+thumb-mode,+vfp2,+vfp2sp,+vfp3,+vfp3d16,+vfp3d16sp,+vfp3sp,-aes,-fp-armv8,-fp-armv8d16,-fp-armv8d16sp,-fp-armv8sp,-fp16,-fp16fml,-fullfp16,-sha2,-vfp4,-vfp4d16,-vfp4d16sp,-vfp4sp" }
attributes #1 = { "min-legal-vector-width"="0" mustprogress "no-trapping-math"="true" nounwind sspstrong "stack-protector-buffer-size"="8" uwtable "frame-pointer"="all" "target-cpu"="generic" "target-features"="+armv7-a,+d32,+dsp,+fp64,+neon,+thumb-mode,+vfp2,+vfp2sp,+vfp3,+vfp3d16,+vfp3d16sp,+vfp3sp,-aes,-fp-armv8,-fp-armv8d16,-fp-armv8d16sp,-fp-armv8sp,-fp16,-fp16fml,-fullfp16,-sha2,-vfp4,-vfp4d16,-vfp4d16sp,-vfp4sp" }
attributes #2 = { nounwind }

!llvm.module.flags = !{!0, !1, !2}
!llvm.ident = !{!3}
!0 = !{i32 1, !"wchar_size", i32 4}
!1 = !{i32 7, !"PIC Level", i32 2}
!2 = !{i32 1, !"min_enum_size", i32 4}
!3 = !{!"Xamarin.Android remotes/origin/d17-5 @ 45b0e144f73b2c8747d8b5ec8cbd3b55beca67f0"}
!llvm.linker.options = !{}
