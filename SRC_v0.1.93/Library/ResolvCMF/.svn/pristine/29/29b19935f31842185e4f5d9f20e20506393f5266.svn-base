namespace Resolv.CMF.Entities
{
    public interface IOrderedCollectionPropertyValue
    {
        int FirstIndex { get; }
        int LastIndex { get; }
        bool ContainsKey(int index);
        bool TryGetValue(int index, out object value);

        /// <summary>
        /// This will return an incrementing counter everytime it's called.
        /// </summary>
        int RequestNewIndex();

        object GetValue(int index);
        OperationResult SetValue(int index, object value, PropertySetArgs propertySetArgs, out object previousValue);
        void InsertValue(int index, object value, PropertySetArgs propertySetArgs);

        OperationResult DeleteValue(int index, PropertySetArgs propertySetArgs, out object previousValue);

        T GetValueAs<T>(int index);
        bool TryGetValueAs<T>(int index, out T item);
    }
}