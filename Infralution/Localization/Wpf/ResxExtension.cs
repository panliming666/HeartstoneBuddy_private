using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Resources;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Interop;
using System.Windows.Markup;
using System.Windows.Media.Imaging;

namespace Infralution.Localization.Wpf
{
	/// <summary>
	/// A markup extension to allow resources for WPF Windows and controls to be retrieved
	/// from an embedded resource (resx) file associated with the window or control
	/// </summary>
	/// <remarks>
	///
	/// </remarks>
	[ContentProperty("Children")]
	[MarkupExtensionReturnType(typeof(object))]
	public class ResxExtension : ManagedMarkupExtension
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class Class35
		{
			public static readonly Class35 Instance9 = new Class35();

			public static Predicate<WeakReference> Instance9__15_0;

			internal bool method_0(WeakReference weakReference_0)
			{
				return weakReference_0.IsAlive;
			}
		}

		private string string_0;

		private string string_1;

		private string string_2;

		private string string_3;

		private ResourceManager resourceManager_0;

		private Binding binding_0;

		private Collection<ResxExtension> collection_0 = new Collection<ResxExtension>();

		private static Dictionary<string, WeakReference> dictionary_0 = new Dictionary<string, WeakReference>();

		private static MarkupExtensionManager markupExtensionManager_0 = new MarkupExtensionManager(40);

		[CompilerGenerated]
		private static GetResourceHandler getResourceHandler_0;

		/// <summary>
		/// The ResxName attached property
		/// </summary>
		public static readonly DependencyProperty DefaultResxNameProperty = DependencyProperty.RegisterAttached("DefaultResxName", typeof(string), typeof(ResxExtension), new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender | FrameworkPropertyMetadataOptions.Inherits, smethod_0));

		/// <summary>
		/// The fully qualified name of the embedded resx (without .resources) to get
		/// the resource from
		/// </summary>
		public string ResxName
		{
			get
			{
				string text = string_0;
				if (string.IsNullOrEmpty(text))
				{
					if (string_1 == null)
					{
						WeakReference weakReference = base.TargetObjects.Find((WeakReference weakReference_0) => weakReference_0.IsAlive);
						if (weakReference != null && weakReference.Target is DependencyObject)
						{
							string_1 = (weakReference.Target as DependencyObject).GetValue(DefaultResxNameProperty) as string;
						}
					}
					text = string_1;
				}
				return text;
			}
			set
			{
				string_0 = value;
			}
		}

		/// <summary>
		/// The name of the resource key
		/// </summary>
		public string Key
		{
			get
			{
				return string_2;
			}
			set
			{
				string_2 = value;
			}
		}

		/// <summary>
		/// The default value to use if the resource can't be found
		/// </summary>
		/// <remarks>
		/// This particularly useful for properties which require non-null
		/// values because it allows the page to be displayed even if
		/// the resource can't be loaded
		/// </remarks>
		public string DefaultValue
		{
			get
			{
				return string_3;
			}
			set
			{
				string_3 = value;
			}
		}

		/// <summary>
		/// The child Resx elements (if any) 
		/// </summary>
		/// <remarks>
		/// You can nest Resx elements in this case the parent Resx element
		/// value is used as a format string to format the values from child Resx
		/// elements similar to a <see cref="T:System.Windows.Data.MultiBinding" /> eg If a Resx has two 
		/// child elements then you 
		/// </remarks>
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		public Collection<ResxExtension> Children => collection_0;

		/// <summary>
		/// Return the associated binding for the extension
		/// </summary>
		public Binding Binding
		{
			get
			{
				if (binding_0 == null)
				{
					binding_0 = new Binding();
				}
				return binding_0;
			}
		}

		/// <summary>
		/// Use the Resx value to format bound data.  See <see cref="P:System.Windows.Data.Binding.ElementName" />.
		/// </summary>
		[DefaultValue(null)]
		public string BindingElementName
		{
			get
			{
				return Binding.ElementName;
			}
			set
			{
				Binding.ElementName = value;
			}
		}

		/// <summary>
		/// Use the Resx value to format bound data.  See <see cref="P:System.Windows.Data.Binding.Path" />.
		/// </summary>
		[DefaultValue(null)]
		public PropertyPath BindingPath
		{
			get
			{
				return Binding.Path;
			}
			set
			{
				Binding.Path = value;
			}
		}

		/// <summary>
		/// Use the Resx value to format bound data.  See <see cref="P:System.Windows.Data.Binding.RelativeSource" />.
		/// </summary>
		[DefaultValue(null)]
		public RelativeSource BindingRelativeSource
		{
			get
			{
				return Binding.RelativeSource;
			}
			set
			{
				Binding.RelativeSource = value;
			}
		}

		/// <summary>
		/// Use the Resx value to format bound data.  See <see cref="P:System.Windows.Data.Binding.Source" />.
		/// </summary>
		[DefaultValue(null)]
		public object BindingSource
		{
			get
			{
				return Binding.Source;
			}
			set
			{
				Binding.Source = value;
			}
		}

		/// <summary>
		/// Use the Resx value to format bound data.  See <see cref="P:System.Windows.Data.Binding.XPath" />.
		/// </summary>
		[DefaultValue(null)]
		public string BindingXPath
		{
			get
			{
				return Binding.XPath;
			}
			set
			{
				Binding.XPath = value;
			}
		}

		/// <summary>
		/// Use the Resx value to format bound data.  See <see cref="P:System.Windows.Data.Binding.Converter" />.
		/// </summary>
		[DefaultValue(null)]
		public IValueConverter BindingConverter
		{
			get
			{
				return Binding.Converter;
			}
			set
			{
				Binding.Converter = value;
			}
		}

		/// <summary>
		/// Use the Resx value to format bound data.  See <see cref="P:System.Windows.Data.BindingBase.BindingGroupName" />.
		/// </summary>
		[DefaultValue(null)]
		public string BindingGroupName
		{
			get
			{
				return Binding.BindingGroupName;
			}
			set
			{
				Binding.BindingGroupName = value;
			}
		}

		/// <summary>
		/// Use the Resx value to format bound data.  See <see cref="P:System.Windows.Data.Binding.ConverterCulture" />.
		/// </summary>
		[DefaultValue(null)]
		public CultureInfo BindingConverterCulture
		{
			get
			{
				return Binding.ConverterCulture;
			}
			set
			{
				Binding.ConverterCulture = value;
			}
		}

		/// <summary>
		/// Use the Resx value to format bound data.  See <see cref="P:System.Windows.Data.Binding.ConverterParameter" />.
		/// </summary>
		[DefaultValue(null)]
		public object BindingConverterParameter
		{
			get
			{
				return Binding.ConverterParameter;
			}
			set
			{
				Binding.ConverterParameter = value;
			}
		}

		/// <summary>
		/// Use the Resx value to format bound data.  See <see cref="P:System.Windows.Data.Binding.BindsDirectlyToSource" />.
		/// </summary>
		[DefaultValue(false)]
		public bool BindsDirectlyToSource
		{
			get
			{
				return Binding.BindsDirectlyToSource;
			}
			set
			{
				Binding.BindsDirectlyToSource = value;
			}
		}

		/// <summary>
		/// Use the Resx value to format bound data.  See <see cref="P:System.Windows.Data.Binding.Mode" />.
		/// </summary>
		[DefaultValue(BindingMode.Default)]
		public BindingMode BindingMode
		{
			get
			{
				return Binding.Mode;
			}
			set
			{
				Binding.Mode = value;
			}
		}

		/// <summary>
		/// Use the Resx value to format bound data.  See <see cref="P:System.Windows.Data.Binding.NotifyOnSourceUpdated" />.
		/// </summary>
		[DefaultValue(false)]
		public bool BindingNotifyOnSourceUpdated
		{
			get
			{
				return Binding.NotifyOnSourceUpdated;
			}
			set
			{
				Binding.NotifyOnSourceUpdated = value;
			}
		}

		/// <summary>
		/// Use the Resx value to format bound data.  See <see cref="P:System.Windows.Data.Binding.NotifyOnTargetUpdated" />.
		/// </summary>
		[DefaultValue(false)]
		public bool BindingNotifyOnTargetUpdated
		{
			get
			{
				return Binding.NotifyOnTargetUpdated;
			}
			set
			{
				Binding.NotifyOnTargetUpdated = value;
			}
		}

		/// <summary>
		/// Use the Resx value to format bound data.  See <see cref="P:System.Windows.Data.Binding.NotifyOnValidationError" />.
		/// </summary>
		[DefaultValue(false)]
		public bool BindingNotifyOnValidationError
		{
			get
			{
				return Binding.NotifyOnValidationError;
			}
			set
			{
				Binding.NotifyOnValidationError = value;
			}
		}

		/// <summary>
		/// Use the Resx value to format bound data.  See <see cref="P:System.Windows.Data.Binding.AsyncState" />.
		/// </summary>
		[DefaultValue(null)]
		public object BindingAsyncState
		{
			get
			{
				return Binding.AsyncState;
			}
			set
			{
				Binding.AsyncState = value;
			}
		}

		/// <summary>
		/// Use the Resx value to format bound data.  See <see cref="P:System.Windows.Data.Binding.IsAsync" />.
		/// </summary>
		[DefaultValue(false)]
		public bool BindingIsAsync
		{
			get
			{
				return Binding.IsAsync;
			}
			set
			{
				Binding.IsAsync = value;
			}
		}

		/// <summary>
		/// Use the Resx value to format bound data.  See <see cref="P:System.Windows.Data.BindingBase.FallbackValue" />.
		/// </summary>
		[DefaultValue(null)]
		public object BindingFallbackValue
		{
			get
			{
				return Binding.FallbackValue;
			}
			set
			{
				Binding.FallbackValue = value;
			}
		}

		/// <summary>
		/// Use the Resx value to format bound data.  See <see cref="P:System.Windows.Data.BindingBase.TargetNullValue" />.
		/// </summary>
		[DefaultValue(null)]
		public object BindingTargetNullValue
		{
			get
			{
				return Binding.TargetNullValue;
			}
			set
			{
				Binding.TargetNullValue = value;
			}
		}

		/// <summary>
		/// Use the Resx value to format bound data.  See <see cref="P:System.Windows.Data.Binding.ValidatesOnDataErrors" />.
		/// </summary>
		[DefaultValue(false)]
		public bool BindingValidatesOnDataErrors
		{
			get
			{
				return Binding.ValidatesOnDataErrors;
			}
			set
			{
				Binding.ValidatesOnDataErrors = value;
			}
		}

		/// <summary>
		/// Use the Resx value to format bound data.  See <see cref="P:System.Windows.Data.Binding.ValidatesOnExceptions" />.
		/// </summary>
		[DefaultValue(false)]
		public bool BindingValidatesOnExceptions
		{
			get
			{
				return Binding.ValidatesOnExceptions;
			}
			set
			{
				Binding.ValidatesOnExceptions = value;
			}
		}

		/// <summary>
		/// Use the Resx value to format bound data.  See <see cref="P:System.Windows.Data.Binding.UpdateSourceTrigger" />.
		/// </summary>
		[DefaultValue(UpdateSourceTrigger.Default)]
		public UpdateSourceTrigger BindingUpdateSourceTrigger
		{
			get
			{
				return Binding.UpdateSourceTrigger;
			}
			set
			{
				Binding.UpdateSourceTrigger = value;
			}
		}

		/// <summary>
		/// Use the Resx value to format bound data.  See <see cref="P:System.Windows.Data.Binding.ValidationRules" />.
		/// </summary>
		[DefaultValue(false)]
		public Collection<ValidationRule> BindingValidationRules => Binding.ValidationRules;

		/// <summary>
		/// Return the MarkupManager for this extension
		/// </summary>
		public static MarkupExtensionManager MarkupManager => markupExtensionManager_0;

		private bool Boolean_0
		{
			get
			{
				if (binding_0 != null)
				{
					if (binding_0.Source == null && binding_0.RelativeSource == null && binding_0.ElementName == null && binding_0.XPath == null)
					{
						return binding_0.Path != null;
					}
					return true;
				}
				return false;
			}
		}

		private bool Boolean_1 => collection_0.Count > 0;

		private bool Boolean_2 => base.TargetPropertyType == typeof(Collection<ResxExtension>);

		/// <summary>
		/// This event allows a designer or preview application (such as Globalizer.NET) to
		/// intercept calls to get resources and provide the values instead dynamically
		/// </summary>
		public static event GetResourceHandler GetResource
		{
			[CompilerGenerated]
			add
			{
				GetResourceHandler getResourceHandler = getResourceHandler_0;
				GetResourceHandler getResourceHandler2;
				do
				{
					getResourceHandler2 = getResourceHandler;
					GetResourceHandler value2 = (GetResourceHandler)Delegate.Combine(getResourceHandler2, value);
					getResourceHandler = Interlocked.CompareExchange(ref getResourceHandler_0, value2, getResourceHandler2);
				}
				while ((object)getResourceHandler != getResourceHandler2);
			}
			[CompilerGenerated]
			remove
			{
				GetResourceHandler getResourceHandler = getResourceHandler_0;
				GetResourceHandler getResourceHandler2;
				do
				{
					getResourceHandler2 = getResourceHandler;
					GetResourceHandler value2 = (GetResourceHandler)Delegate.Remove(getResourceHandler2, value);
					getResourceHandler = Interlocked.CompareExchange(ref getResourceHandler_0, value2, getResourceHandler2);
				}
				while ((object)getResourceHandler != getResourceHandler2);
			}
		}

		/// <summary>
		/// Create a new instance of the markup extension
		/// </summary>
		public ResxExtension()
			: base(markupExtensionManager_0)
		{
		}

		/// <summary>
		/// Create a new instance of the markup extension
		/// </summary>
		/// <param name="key">The key used to get the value from the resources</param>
		public ResxExtension(string key)
			: base(markupExtensionManager_0)
		{
			string_2 = key;
		}

		/// <summary>
		/// Return the value for this instance of the Markup Extension
		/// </summary>
		/// <param name="serviceProvider">The service provider</param>
		/// <returns>The value of the element</returns>
		public override object ProvideValue(IServiceProvider serviceProvider)
		{
			object obj = null;
			RegisterTarget(serviceProvider);
			if (base.IsInDesignMode)
			{
				CultureManager.smethod_1();
			}
			if (string.IsNullOrEmpty(Key) && !Boolean_0)
			{
				throw new ArgumentException("You must set the resource Key or Binding properties");
			}
			if (base.TargetProperty != null && !Boolean_2)
			{
				if (Boolean_1)
				{
					return method_1().ProvideValue(serviceProvider);
				}
				if (Boolean_0)
				{
					return method_0().ProvideValue(serviceProvider);
				}
				return GetValue();
			}
			return this;
		}

		/// <summary>
		/// Use the Markup Manager to update all targets
		/// </summary>
		public static void UpdateAllTargets()
		{
			markupExtensionManager_0.UpdateAllTargets();
		}

		/// <summary>
		/// Update the ResxExtension target with the given key
		/// </summary>
		public static void UpdateTarget(string key)
		{
			foreach (ResxExtension activeExtension in markupExtensionManager_0.ActiveExtensions)
			{
				if (activeExtension.Key == key)
				{
					activeExtension.UpdateTargets();
				}
			}
		}

		/// <summary>
		/// Get the DefaultResxName attached property for the given target
		/// </summary>
		/// <param name="target">The Target object</param>
		/// <returns>The name of the Resx</returns>
		[AttachedPropertyBrowsableForChildren(IncludeDescendants = true)]
		public static string GetDefaultResxName(DependencyObject target)
		{
			return (string)target.GetValue(DefaultResxNameProperty);
		}

		/// <summary>
		/// Set the DefaultResxName attached property for the given target
		/// </summary>
		/// <param name="target">The Target object</param>
		/// <param name="value">The name of the Resx</param>
		public static void SetDefaultResxName(DependencyObject target, string value)
		{
			target.SetValue(DefaultResxNameProperty, value);
		}

		private Binding method_0()
		{
			Binding binding = new Binding();
			if (Boolean_0)
			{
				if (binding_0.ElementName != null)
				{
					binding.ElementName = binding_0.ElementName;
				}
				if (binding_0.RelativeSource != null)
				{
					binding.RelativeSource = binding_0.RelativeSource;
				}
				if (binding_0.Source != null)
				{
					binding.Source = binding_0.Source;
				}
				binding.AsyncState = binding_0.AsyncState;
				binding.BindingGroupName = binding_0.BindingGroupName;
				binding.BindsDirectlyToSource = binding_0.BindsDirectlyToSource;
				binding.Converter = binding_0.Converter;
				binding.ConverterCulture = binding_0.ConverterCulture;
				binding.ConverterParameter = binding_0.ConverterParameter;
				binding.FallbackValue = binding_0.FallbackValue;
				binding.IsAsync = binding_0.IsAsync;
				binding.Mode = binding_0.Mode;
				binding.NotifyOnSourceUpdated = binding_0.NotifyOnSourceUpdated;
				binding.NotifyOnTargetUpdated = binding_0.NotifyOnTargetUpdated;
				binding.NotifyOnValidationError = binding_0.NotifyOnValidationError;
				binding.Path = binding_0.Path;
				binding.TargetNullValue = binding_0.TargetNullValue;
				binding.UpdateSourceTrigger = binding_0.UpdateSourceTrigger;
				binding.ValidatesOnDataErrors = binding_0.ValidatesOnDataErrors;
				binding.ValidatesOnExceptions = binding_0.ValidatesOnExceptions;
				foreach (ValidationRule validationRule in binding_0.ValidationRules)
				{
					binding.ValidationRules.Add(validationRule);
				}
				binding.XPath = binding_0.XPath;
				binding.StringFormat = GetValue() as string;
			}
			else
			{
				binding.Source = GetValue();
			}
			return binding;
		}

		private MultiBinding method_1()
		{
			MultiBinding multiBinding = new MultiBinding();
			foreach (ResxExtension item in collection_0)
			{
				if (item.ResxName == null)
				{
					item.ResxName = ResxName;
				}
				multiBinding.Bindings.Add(item.method_0());
			}
			multiBinding.StringFormat = GetValue() as string;
			return multiBinding;
		}

		/// <summary>
		/// Return the value for the markup extension
		/// </summary>
		/// <returns>The value from the resources if possible otherwise the default value</returns>
		protected override object GetValue()
		{
			if (string.IsNullOrEmpty(Key))
			{
				return null;
			}
			object obj = null;
			if (!string.IsNullOrEmpty(ResxName))
			{
				try
				{
					if (getResourceHandler_0 != null)
					{
						obj = getResourceHandler_0(ResxName, Key, CultureManager.UICulture);
					}
					if (obj == null)
					{
						if (resourceManager_0 == null)
						{
							resourceManager_0 = method_4(ResxName);
						}
						if (resourceManager_0 != null)
						{
							obj = resourceManager_0.GetObject(Key, CultureManager.UICulture);
						}
					}
					if (!Boolean_2)
					{
						obj = method_5(obj);
					}
				}
				catch
				{
				}
			}
			if (obj == null)
			{
				obj = method_6(Key);
			}
			return obj;
		}

		/// <summary>
		/// Update the given target when the culture changes
		/// </summary>
		/// <param name="target">The target to update</param>
		protected override void UpdateTarget(object target)
		{
			if (Boolean_2)
			{
				return;
			}
			if (Boolean_1)
			{
				FrameworkElement frameworkElement = target as FrameworkElement;
				if (frameworkElement != null)
				{
					MultiBinding binding = method_1();
					frameworkElement.SetBinding(base.TargetProperty as DependencyProperty, binding);
				}
			}
			else if (Boolean_0)
			{
				FrameworkElement frameworkElement2 = target as FrameworkElement;
				if (frameworkElement2 != null)
				{
					Binding binding2 = method_0();
					frameworkElement2.SetBinding(base.TargetProperty as DependencyProperty, binding2);
				}
			}
			else
			{
				base.UpdateTarget(target);
			}
		}

		private bool method_2(Assembly assembly_0, string string_4)
		{
			if (assembly_0.GetType().Name == "AssemblyBuilder")
			{
				return false;
			}
			try
			{
				string[] manifestResourceNames = assembly_0.GetManifestResourceNames();
				string text = string_4.ToLower() + ".resources";
				string[] array = manifestResourceNames;
				for (int i = 0; i < array.Length; i++)
				{
					if (array[i].ToLower() == text)
					{
						return true;
					}
				}
			}
			catch
			{
			}
			return false;
		}

		private Assembly method_3()
		{
			Assembly entryAssembly = Assembly.GetEntryAssembly();
			if (entryAssembly != null && method_2(entryAssembly, ResxName))
			{
				return entryAssembly;
			}
			Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
			int num = 0;
			Assembly assembly;
			while (true)
			{
				if (num < assemblies.Length)
				{
					assembly = assemblies[num];
					string fullName = assembly.FullName;
					if (!fullName.StartsWith("Microsoft.") && !fullName.StartsWith("System.") && !fullName.StartsWith("System,") && !fullName.StartsWith("mscorlib,") && !fullName.StartsWith("PresentationFramework,") && !fullName.StartsWith("WindowsBase,") && method_2(assembly, ResxName))
					{
						break;
					}
					num++;
					continue;
				}
				return null;
			}
			return assembly;
		}

		private ResourceManager method_4(string string_4)
		{
			WeakReference value = null;
			ResourceManager resourceManager = null;
			if (string_4 == null)
			{
				return null;
			}
			if (dictionary_0.TryGetValue(string_4, out value))
			{
				resourceManager = value.Target as ResourceManager;
				if (resourceManager == null)
				{
					dictionary_0.Remove(string_4);
				}
			}
			if (resourceManager == null)
			{
				Assembly assembly = method_3();
				if (assembly != null)
				{
					resourceManager = new ResourceManager(string_4, assembly);
				}
				dictionary_0.Add(string_4, new WeakReference(resourceManager));
			}
			return resourceManager;
		}

		[DllImport("gdi32.dll")]
		private static extern bool DeleteObject(IntPtr intptr_0);

		private object method_5(object object_1)
		{
			object obj = null;
			BitmapSource bitmapSource = null;
			if (object_1 is Icon)
			{
				Icon icon = object_1 as Icon;
				using MemoryStream memoryStream = new MemoryStream();
				icon.Save(memoryStream);
				memoryStream.Seek(0L, SeekOrigin.Begin);
				bitmapSource = BitmapFrame.Create(memoryStream);
			}
			else if (object_1 is Bitmap)
			{
				IntPtr hbitmap = (object_1 as Bitmap).GetHbitmap();
				bitmapSource = Imaging.CreateBitmapSourceFromHBitmap(hbitmap, IntPtr.Zero, Int32Rect.Empty, BitmapSizeOptions.FromEmptyOptions());
				bitmapSource.Freeze();
				DeleteObject(hbitmap);
			}
			if (bitmapSource != null)
			{
				obj = ((!(base.TargetPropertyType == typeof(object))) ? ((object)bitmapSource) : ((object)new System.Windows.Controls.Image
				{
					Source = bitmapSource,
					Width = bitmapSource.Width,
					Height = bitmapSource.Height
				}));
			}
			else
			{
				obj = object_1;
				Type targetPropertyType = base.TargetPropertyType;
				if (targetPropertyType != null && object_1 is string && targetPropertyType != typeof(string) && targetPropertyType != typeof(object))
				{
					obj = TypeDescriptor.GetConverter(targetPropertyType).ConvertFromInvariantString(object_1 as string);
				}
			}
			return obj;
		}

		private object method_6(string string_4)
		{
			object result = string_3;
			Type targetPropertyType = base.TargetPropertyType;
			if (string_3 == null)
			{
				if (targetPropertyType == typeof(string) || targetPropertyType == typeof(object) || Boolean_2)
				{
					result = "#" + string_4;
				}
			}
			else if (targetPropertyType != null && targetPropertyType != typeof(string) && targetPropertyType != typeof(object))
			{
				try
				{
					result = TypeDescriptor.GetConverter(targetPropertyType).ConvertFromInvariantString(string_3);
					return result;
				}
				catch
				{
					return result;
				}
			}
			return result;
		}

		private static void smethod_0(DependencyObject dependencyObject_0, DependencyPropertyChangedEventArgs dependencyPropertyChangedEventArgs_0)
		{
			if (!DesignerProperties.GetIsInDesignMode(dependencyObject_0))
			{
				return;
			}
			foreach (ResxExtension activeExtension in MarkupManager.ActiveExtensions)
			{
				if (activeExtension.IsTarget(dependencyObject_0))
				{
					activeExtension.resourceManager_0 = null;
					activeExtension.string_1 = dependencyPropertyChangedEventArgs_0.NewValue as string;
					activeExtension.UpdateTarget(dependencyObject_0);
				}
			}
		}
	}
}
