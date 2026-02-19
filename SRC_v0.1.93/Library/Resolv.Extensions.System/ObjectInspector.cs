using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using System.Text;


namespace Resolv.Extensions.System
{
    #region Supporting Types

    public sealed class ObjectInspectorOptions
    {
        public ObjectInspectorOptions()
        {
            this.PropertyIndentTemplate = "\t";
            this.ObjectTemplateClosing = "\r\n";
            this.PropertyTemplateClosing = "\r\n";
            this.PropertyValueTemplateOpening = ": ";
        }


        public string ObjectTemplateOpening { get; set; }
        public string ObjectTemplateClosing { get; set; }

        public string PropertyTemplateOpening { get; set; }
        public string PropertyTemplateClosing { get; set; }

        public string PropertyNameTemplateOpening { get; set; }
        public string PropertyNameTemplateClosing { get; set; }

        public string PropertyValueTemplateOpening { get; set; }
        public string PropertyValueTemplateClosing { get; set; }

        public string PropertyValueNullTemplate { get; set; }

        public string PropertyIndentTemplate { get; set; }
    }

    public sealed class PropertyValueInfo
    {
        public PropertyValueInfo(PropertyInfo property, object value)
        {
            this.Property = property;
            this.Value = value;
        }

        public PropertyInfo Property { get; private set; }

        public object Value { get; private set; }

        public string GetValueString(ObjectInspectorOptions options)
        {
            if (this.Value == null)
                return options.PropertyValueNullTemplate;

            return this.Value.ToString();
        }
    }


    #endregion



    public class ObjectInspector
    {
        public static readonly ObjectInspectorOptions OptionsText = new ObjectInspectorOptions() { };

        public static readonly ObjectInspectorOptions OptionsHtml = new ObjectInspectorOptions()
        {
            ObjectTemplateOpening = "<ul class=\"object-instance\">",
            ObjectTemplateClosing = "</ul>\r\n",

            PropertyTemplateOpening = "<li class=\"object-property\">",
            PropertyTemplateClosing = "</span>\r\n",

            PropertyNameTemplateOpening = "<span class=\"property-name\">",
            PropertyNameTemplateClosing = "</span>\r\n",
            PropertyValueTemplateOpening = "<span class=\"property-value\">",
            PropertyValueTemplateClosing = "</span>\r\n",

            PropertyIndentTemplate = "\t"
        };



#pragma warning disable IDE0051 // Remove unused private members
        private int _level;
        //private readonly int _indentSize;

        private readonly StringBuilder _stringBuilder;
        private readonly List<int> _hashListOfFoundElements;
        private readonly ObjectInspectorOptions _options;
#pragma warning restore IDE0051 // Remove unused private members


        private ObjectInspector(ObjectInspectorOptions options)
        {
            throw new NotImplementedException("TODO: Implement ObjectInspector based on code from ObjectDumper");
        }

        //TODO: Implement highly customisable version of ObjectDumper, allowing output of HTML, or walking of heirarchial object model compatible with WPF TreeView

        public static string Dump(object target, ObjectInspectorOptions options = null)
        {
            throw new NotImplementedException("TODO: Implement ObjectInspector based on code from ObjectDumper");
        }
    }
}
