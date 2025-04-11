#if UNO_REFERENCE_API
#nullable enable

using System;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.JavaScript;

namespace Uno.UI.NativeElementHosting;

/// <summary>
/// A managed handle to a DOM HTMLElement.
/// </summary>
public sealed partial class BrowserHtmlElement : IDisposable
{
	private GCHandle? _gcHandle;

	/// <summary>
	/// The native HTMLElement id.
	/// </summary>
	public string ElementId { get; }

	private BrowserHtmlElement()
	{
		if (!OperatingSystem.IsBrowser())
		{
			throw new NotSupportedException($"{nameof(BrowserHtmlElement)} is only supported on WebAssembly.");
		}

		_gcHandle = GCHandle.Alloc(this, GCHandleType.Weak);
		var handle = GCHandle.ToIntPtr(_gcHandle.Value);
		ElementId = "uno-" + handle;
	}

	private BrowserHtmlElement(string elementId)
	{
		if (!OperatingSystem.IsBrowser())
		{
			throw new NotSupportedException($"{nameof(BrowserHtmlElement)} is only supported on the Wasm target with the skia backend.");
		}

		ElementId = elementId;
	}

	/// <summary>
	/// Creates an HTML element and wraps it in a <see cref="BrowserHtmlElement"/>
	/// instance to be managed by Uno's native element hosting logic. After this call,
	/// the HTML element is considered owned by the returned <see cref="BrowserHtmlElement"/>
	/// instance and will handle the dimensions and placement of the element in the DOM.
	/// </summary>
	/// <param name="elementId">The id that will be set to the created element. This id must be globally unique.</param>
	/// <param name="tagName">The HTML tag name of the created element.</param>
	public static BrowserHtmlElement CreateHtmlElement(string elementId, string tagName)
	{
		CreateHtmlElementAndAddToStore(elementId, tagName);
		return new BrowserHtmlElement(elementId);
	}

	/// <summary>
	/// Creates an element with the given tag name and a random id.
	/// </summary>
	/// <param name="tagName">Tag name.</param>
	/// <returns>Element instance.</returns>
	public static BrowserHtmlElement CreateHtmlElement(string tagName)
	{
		var element = new BrowserHtmlElement();
		CreateHtmlElementAndAddToStore(element.ElementId, tagName);
		return element;
	}

	/// <summary>
	/// Wraps a preexisting HTML element in the DOM in a <see cref="BrowserHtmlElement"/>
	/// instance to be managed by Uno's native element hosting logic. After this call,
	/// the HTML element is considered owned by the returned <see cref="BrowserHtmlElement"/>
	/// instance and will handle the dimensions and placement of the element in the DOM.
	/// </summary>
	/// <param name="elementId">The id of the element. The DOM must contain an element with this id.</param>
	public static BrowserHtmlElement OwnHtmlElement(string elementId)
	{
		AddToStore(elementId);
		return new BrowserHtmlElement(elementId);
	}

	[JSImport($"globalThis.Uno.UI.NativeElementHosting.BrowserHtmlElement.createHtmlElementAndAddToStore")]
	private static partial void CreateHtmlElementAndAddToStore(string id, string tagName);

	[JSImport($"globalThis.Uno.UI.NativeElementHosting.BrowserHtmlElement.addToStore")]
	private static partial void AddToStore(string id);

	[JSImport($"globalThis.Uno.UI.NativeElementHosting.BrowserHtmlElement.disposeHtmlElement")]
	private static partial bool DisposeHtmlElement(string id);

	public void Dispose() => DisposeHtmlElement(ElementId);
}
#endif
