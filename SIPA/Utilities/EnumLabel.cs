using System;
namespace SIPA.Utilities
{
    public class EnumLabel : Attribute
    {
        public string Label { get; private set; }

        public EnumLabel(string label) => this.Label = label;
    }
}

