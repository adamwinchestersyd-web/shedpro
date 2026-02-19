using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Resolv.CMF.Entities;

namespace Resolv.CMF
{
    public interface INamedCMFObject : ICMFObject
    {
        /// <summary>
        /// Gets or sets the native Id of the Object
        /// </summary>
        Guid Id { get; set; }

        /// <summary>
        /// Gets or sets a unique name for the Object
        /// </summary>
        string Name { get; set; }


        /// <summary>
        /// Gets or sets the namespace (domain) that the Object exists within
        /// </summary>
        Domain Domain { get; set; }

        /// <summary>
        /// Gets or sets the Id of the namespace (domain) that the Object exists within
        /// </summary>
        Guid DomainId { get; set; }
    }
}
