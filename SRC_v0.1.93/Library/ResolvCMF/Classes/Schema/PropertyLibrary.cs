using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Reflection;

using System.Diagnostics;

using Resolv.CMF.Entities;



namespace Resolv.CMF.Schema
{
    public sealed class PropertyLibrary : NamedCMFObjectLibrary<Property, Property.CMFType> 
    {
        internal PropertyLibrary(CMFEnvironment environment)
            : base(environment)
        {
            // Ensure two-way linkage to environment + perform other custom initialisation
            this.Initialize();
        }



        public override CMFObjectLibraryBehaviour LibraryBehaviour
        {
            get { return CMFObjectLibraryBehaviour.AuthorativeLibrary; }
        }

        protected override NamedCMFObjectLibrary<Property, Property.CMFType> GetEnvironmentLibrary(CMFEnvironment environment)
        {
            return environment.Properties;
        }

        protected override void SetEnvironmentLibrary(CMFEnvironment environment, NamedCMFObjectLibrary<Property, Property.CMFType> library)
        {
            if (!(library is PropertyLibrary))
                throw new ArgumentException("library must be a PropertyLibrary", "library");

            environment.Properties = library as PropertyLibrary;
        }
    }
}
