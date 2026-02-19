using System;

namespace Resolv.CMF.Schema
{
    public enum PropertyScope : int
    {
        /// <summary>
        /// Property values will be defined per instance ("instance" properties)
        /// </summary>
        Entity = 1,

        /// <summary>
        /// Property values will be defined per entity class ("classifier" properties)
        /// </summary>
        Class = 2
    }


    /// <summary>
    /// Specifies the basic nature of a property value type (whether it is a value, such 
    /// as a string or an int -- or a reference to an object in the CMF).
    /// </summary>
    [Flags]
    public enum PropertyValueTypeSemantics
    {
        UNDEFINED = 0,

        Value = 0x1,

        ObjectReference = 0x2,
        EntityReference = 0x4,

        /// <summary>
        /// Reference is a link only. All references are links
        /// </summary>
        ReferenceIsLink = 0x10,

        /// <summary>
        /// This flag indicates whether a "link" reference points to a dependent (which cannot exist without the source)
        /// </summary>
        ReferenceIsChild = 0x20,                    

        /// <summary>
        /// This flag indicates whether a link points to a dependent (which cannot exist without the source). This is 
        /// slightly different to a child relationship as dependents may be unlinked from their "parent" dependencies 
        /// prior to deletion of the "parent". Entities should only have one parent/child relationship, but may have 
        /// multiple dependent relationships.
        /// </summary>
        //ReferenceIsDependent = 0x40,

        /// <summary>
        /// This flag indicates whether a "link" reference is a circular reference back to a "master" object
        /// </summary>
        ReferenceIsBackpointer = 0x80,              

        ReferenceDeleteCascadingAlways = 0x100,                     // This flag indicates whether a the target of a reference should always be deleted along with the referencing object (as is the case for child links)
        ReferenceDeleteCascadingUnreferenced = 0x200               // This flag indicates whether a the target of a reference should be deleted along with the referencing object if no other objects reference it

    }


    /// <summary>
    /// Specifies where the in-memory copy of a property will be held.
    /// </summary>
    public enum PropertyStorageType : int
    {
        /// <summary>
        /// Specifies that get/set operations on the property will be 
        /// handled by built-in CMF code
        /// </summary>
        CMFStorage = 1,

        /// <summary>
        /// Specifies that get/set operations on the property will be handled 
        /// by CLR property getters/setters
        /// </summary>
        CLRStorage = 2,

        /// <summary>
        /// Specifies that get/set operations on the property will be handled 
        /// by custom delegate code (NOT IMPLEMENTED YET)
        /// </summary>
        CustomStorage = 3
    }
}
