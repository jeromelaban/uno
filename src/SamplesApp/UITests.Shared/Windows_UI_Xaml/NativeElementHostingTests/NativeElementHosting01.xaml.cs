using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Threading.Tasks;
using Uno.UI.Samples.Controls;
using Windows.Foundation;
using Windows.Foundation.Collections;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Navigation;
using Private.Infrastructure;
using Uno.UI.NativeElementHosting;

// The User Control item template is documented at https://go.microsoft.com/fwlink/?LinkId=234236

namespace UITests.Shared.Windows_UI_Xaml.NativeElementHostingTests;

[SampleControlInfo("Native_Hosting", controlName: "NativeElementHosting01")]
public sealed partial class NativeElementHosting01 : UserControl
{
	private BrowserHtmlElement _browserHtmlElement;

	public NativeElementHosting01()
	{
		this.InitializeComponent();

		Loading += (s, e) => {
			_browserHtmlElement = BrowserHtmlElement.CreateHtmlElement("test01", "div");
			_browserHtmlElement.SetHtmlAttribute("src", "https://www.bing.com");
			_browserHtmlElement.SetCssStyle("pointer-events", "all");
			_browserHtmlElement.SetHtmlContent("test html");
			control01.Content = _browserHtmlElement;
			control01.IsHitTestVisible = false;

			_browserHtmlElement.RegisterHtmlEventHandler("pointerdown", NewMethod);
		};

		Unloaded += (s, e) =>
		{
			_browserHtmlElement.UnregisterHtmlEventHandler("pointerdown", NewMethod);
		};
	}

	private void NewMethod(object s, System.Runtime.InteropServices.JavaScript.JSObject e)
		=> Console.WriteLine($"pointerdown event: {s}{e}");
}
