using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Resolv.CMF.Schema
{
    public sealed class SchemaLibrary : NamedCMFObjectLibrary<Schema, Schema.CMFType>
    {
        public SchemaLibrary(CMFEnvironment environment)
            : base(environment)
        {
            // Ensure two-way linkage to environment + perform other custom initialisation
            this.Initialize();
        }


        public override CMFObjectLibraryBehaviour LibraryBehaviour
        {
            get { return CMFObjectLibraryBehaviour.AuthorativeLibrary; }
        }

        protected override NamedCMFObjectLibrary<Schema, Schema.CMFType> GetEnvironmentLibrary(CMFEnvironment environment)
        {
            return environment.Schemata;
        }

        protected override void SetEnvironmentLibrary(CMFEnvironment environment, NamedCMFObjectLibrary<Schema, Schema.CMFType> library)
        {
            if (!(library is SchemaLibrary))
                throw new ArgumentException("library must be an SchemaLibrary", "library");

            environment.Schemata = library as SchemaLibrary;
        }
    }
}
