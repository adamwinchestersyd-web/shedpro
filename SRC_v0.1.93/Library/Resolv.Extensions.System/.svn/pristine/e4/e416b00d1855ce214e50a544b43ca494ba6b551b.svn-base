using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;

namespace Resolv.Extensions.System.Threading
{
    public static class ThreadingExtensions
    {
        /// <summary>
        /// Assigns a value to a field in a thread-safe manner by using a ReaderWriterLockSlim 
        /// to serialise access to the specified field.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="locker"></param>
        /// <param name="field"></param>
        /// <param name="value"></param>
        /// <returns>TRUE if the field value was changed. FALSE if no change was made</returns>
        public static bool SetThreadSafeValue<T>(this ReaderWriterLockSlim locker, ref T field, T value)
        {
            if (locker.IsReadLockHeld)
            {
                throw new InvalidOperationException("Cannot call SetThreadSafeValue inside ReaderWriterLockerSlim for which the thread has a (non-upgradable) read lock");
            }

            // Acquire upgradable read lock if we are not already inside an upgradable read, or write lock.
            bool manageUpgradableReadLock = !locker.IsUpgradeableReadLockHeld && !locker.IsWriteLockHeld; //&& !skipCurrentValueCheck;
            if (manageUpgradableReadLock)
                locker.EnterUpgradeableReadLock();

            try
            {
                // ABORT if nothing to do
                if (EqualityComparer<T>.Default.Equals(field, value))
                    return false;                    

                // Determine whether we need to upgrade to a write lock
                bool manageWriteLock = !locker.IsWriteLockHeld;
                if (manageWriteLock)
                    locker.EnterWriteLock();

                // Assign Value and RETURN value changed
                try
                {
                    field = value;
                    return true;
                }
                finally
                {
                    if (manageWriteLock)
                        locker.ExitWriteLock();
                }
            }
            finally
            {
                if (manageUpgradableReadLock)
                    locker.ExitUpgradeableReadLock();
            }
        }


        public static T GetThreadSafeValue<T>(this ReaderWriterLockSlim locker, ref T field, bool useUpgradableReadLock = false)
        {
            bool manageLock = !locker.IsReadLockHeld && !locker.IsUpgradeableReadLockHeld && !locker.IsWriteLockHeld;

            if (manageLock)
            {
                if (useUpgradableReadLock)
                    locker.EnterUpgradeableReadLock();
                else
                    locker.EnterReadLock();
            }
            try
            {
                return field;
            }
            finally
            {
                if (manageLock)
                {
                    if (useUpgradableReadLock)
                        locker.ExitUpgradeableReadLock();
                    else
                        locker.ExitReadLock();
                }
            }
        }

        public static T GetThreadSafeValue<T>(this ReaderWriterLockSlim locker, Func<T> getter, bool useUpgradableReadLock = false)
        {
            bool manageLock = !locker.IsReadLockHeld && !locker.IsUpgradeableReadLockHeld && !locker.IsWriteLockHeld;

            if (manageLock)
            {
                if (useUpgradableReadLock)
                    locker.EnterUpgradeableReadLock();
                else
                    locker.EnterReadLock();
            }
                
            try
            {
                return getter();
            }
            finally
            {
                if (manageLock)
                {
                    if (useUpgradableReadLock)
                        locker.ExitUpgradeableReadLock();
                    else
                        locker.ExitReadLock();
                }
            }
        }


        /// <summary>
        /// Assigns a value to a field in a thread-safe manner by using a ReaderWriterLockSlim 
        /// to serialise access to the specified code. This method allows recursion (by not 
        /// requesting a write lock if one is already held).
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="locker"></param>
        /// <param name="setMethod">A method that should return TRUE if the underying value(s) were changed</param>
        /// <param name="value"></param>
        /// <returns>TRUE if the field value was changed. FALSE if no change was made</returns>
        public static bool SetThreadSafeValue<T>(this ReaderWriterLockSlim locker, Func<T, bool> setMethod, T value)
        {
            if (locker.IsReadLockHeld)
            {
                throw new InvalidOperationException("Cannot call SetThreadSafeValue inside ReaderWriterLockerSlim for which the thread has a (non-upgradable) read lock");
            }

            // Acquire write lock if we are not already inside a write lock.
            bool manageWriteLock = !locker.IsWriteLockHeld;
            if (manageWriteLock)
            {
                locker.EnterWriteLock();
            }

            try
            {
                // Delegate to specified callback and return result
                return setMethod(value);
            }
            finally
            {
                if (manageWriteLock)
                {
                    locker.ExitWriteLock();
                }
            }
        }


        /// <summary>
        /// Executes arbitrary code in a thread-safe manner by using a ReaderWriterLockSlim 
        /// to serialise access to the specified code. This method allows recursion (by not 
        /// requesting a write lock if one is already held).
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="locker"></param>
        /// <param name="method">A method to execute inside the write lock</param>
        /// <param name="value"></param>
        /// <returns>TRUE if the field value was changed. FALSE if no change was made</returns>
        public static void ExecuteInWriteLock<T>(this ReaderWriterLockSlim locker, Action<T> method, T value)
        {
            if (locker.IsReadLockHeld && !locker.IsUpgradeableReadLockHeld)
            {
                throw new InvalidOperationException("Cannot call SetThreadSafeValue inside ReaderWriterLockerSlim for which the thread has a (non-upgradable) read lock");
            }

            // Acquire write lock if we are not already inside a write lock.
            bool manageWriteLock = !locker.IsWriteLockHeld;
            if (manageWriteLock)
            {
                locker.EnterWriteLock();
            }

            try
            {
                // Delegate to specified callback and return result
                method(value);
            }
            finally
            {
                if (manageWriteLock)
                {
                    locker.ExitWriteLock();
                }
            }
        }


        /// <summary>
        /// Executes arbitrary code in a thread-safe manner by using a ReaderWriterLockSlim 
        /// to serialise access to the specified code. This method allows recursion (by not 
        /// requesting a write lock if one is already held).
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="locker"></param>
        /// <param name="method">A method to execute inside the write lock</param>
        /// <param name="value"></param>
        /// <returns>TRUE if the field value was changed. FALSE if no change was made</returns>
        public static void ExecuteInReadLock<T>(this ReaderWriterLockSlim locker, Action<T> method, T value, bool useUpgradableReadLock = false)
        {
            // Acquire write lock if we are not already inside a write lock.
            bool manageLock = !locker.IsReadLockHeld && !locker.IsUpgradeableReadLockHeld && !locker.IsWriteLockHeld;

            if (manageLock)
            {
                if (useUpgradableReadLock)
                    locker.EnterUpgradeableReadLock();
                else
                    locker.EnterReadLock();
            }


            try
            {
                // Delegate to specified callback and return result
                method(value);
            }
            finally
            {
                if (manageLock)
                {
                    if (useUpgradableReadLock)
                        locker.ExitUpgradeableReadLock();
                    else
                        locker.ExitReadLock();
                }
            }
        }


        /// <summary>
        /// Executes arbitrary code in a thread-safe manner by using a ReaderWriterLockSlim 
        /// to serialise access to the specified code. This method allows recursion (by not 
        /// requesting a write lock if one is already held).
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <typeparam name="TArg"></typeparam>
        /// <param name="locker"></param>
        /// <param name="method"></param>
        /// <param name="methodArgument"></param>
        /// <param name="useUpgradableReadLock"></param>
        /// <returns></returns>
        public static T ExecuteInReadLock<T, TArg>(this ReaderWriterLockSlim locker, Func<TArg, T> method, TArg methodArgument, bool useUpgradableReadLock = false)
        {
            // NOTE: See StackOverflow thread at https://stackoverflow.com/questions/17047122/microsofts-remark-to-readerwriterlockslim-isreadlockheld-iswritelockheld-and-it regarding comments in ReaderWriterLockSlim documentation that says not to do what is done in the code below. Conclusion seems to be that it's ok - but not advised???

            bool manageLock = !locker.IsReadLockHeld && !locker.IsUpgradeableReadLockHeld && !locker.IsWriteLockHeld;

            if (manageLock)
            {
                if (useUpgradableReadLock)
                {
                    locker.EnterUpgradeableReadLock();
                }
                else
                {
                    locker.EnterReadLock();
                }                    
            }

            try
            {
                return method(methodArgument);
            }
            finally
            {
                if (manageLock)
                {
                    if (useUpgradableReadLock)
                    {
                        locker.ExitUpgradeableReadLock();
                    }
                    else
                    {
                        locker.ExitReadLock();
                    }   
                }
            }
        }


        /// <summary>
        /// Ensures that the current thread has write access to this ReaderWriterLockSlim. If method 
        /// is called from within an active write lock then nothing will be done. If there is no 
        /// read lock, or the code is inside an UpgradeableReadLock then a Write lock will be 
        /// opened, and the return argument flagged so that calling code will know to close 
        /// the lock again,.
        /// </summary>
        /// <param name="locker"></param>
        /// <param name="writeLockOpened">Is set to TRUE if a Write Lock was entered as a result of 
        /// calling this method. Calling code must exit the write lock when this value is true</param>
        /// <returns></returns>
        public static void EnsureWriteLock(this ReaderWriterLockSlim locker, out bool writeLockOpened)
        {
            if (locker.IsReadLockHeld && !locker.IsUpgradeableReadLockHeld)
            {
                throw new InvalidOperationException("Cannot call EnsureWriteLock inside ReaderWriterLockerSlim for which the thread has a (non-upgradable) read lock");
            }

            // NOTE: See StackOverflow thread at https://stackoverflow.com/questions/17047122/microsofts-remark-to-readerwriterlockslim-isreadlockheld-iswritelockheld-and-it regarding comments in ReaderWriterLockSlim documentation that says not to do what is done in the code below. Conclusion seems to be that it's ok - but not advised???
            writeLockOpened = false;
            if (locker.IsWriteLockHeld)
            {
                return;
            }


            // Acquire write lock if we are not already inside a write lock.
            locker.EnterWriteLock();

            // FLAG that a write lock was successfully opened
            writeLockOpened = true;                
        }



        public static void EnsureReadLock(this ReaderWriterLockSlim locker, out bool readLockOpened)
        {
            // Acquire read lock if we are not already inside a read lock.
            readLockOpened = false;
            if (locker.IsReadLockHeld)
            {
                return;
            }

            locker.EnterReadLock();

            readLockOpened = true;
        }


        public static void EnsureUpgradableReadLock(this ReaderWriterLockSlim locker, out bool readLockOpened)
        {
            if (locker.IsReadLockHeld && !locker.IsUpgradeableReadLockHeld)
            {
                throw new InvalidOperationException("Cannot call EnsureUpgradableReadLock inside ReaderWriterLockerSlim for which the thread has a (non-upgradable) read lock");
            }

            // Acquire write lock if we are not already inside a write lock.
            readLockOpened = !locker.IsUpgradeableReadLockHeld;
            if (readLockOpened)
            {
                locker.EnterUpgradeableReadLock();
            }
        }

    }
}
