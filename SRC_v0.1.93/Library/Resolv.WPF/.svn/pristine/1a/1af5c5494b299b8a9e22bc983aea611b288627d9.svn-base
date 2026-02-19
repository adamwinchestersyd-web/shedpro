using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Input;
using System.Windows.Threading;

namespace Resolv.WPF
{

        /// <summary>
        /// Contains helper methods for UI, so far just one for 
        /// showing a waitcursor. See http://stackoverflow.com/questions/3480966/display-hourglass-when-application-is-busy
        /// </summary>
        public static class UiServices
        {

            #region Busy State Management

            /// <summary>
            /// A value indicating whether the UI is currently busy
            /// </summary>
            private static bool _isBusy;


            /// <summary>
            /// Sets the busystate as busy, showing a busy cursor. The cursor will return to normal 
            /// automatically when dispatcher thread is idle.
            /// </summary>
            public static void SetBusyState()
            {
                DoSetBusyState(true);
            }

            /// <summary>
            /// Sets the busystate to busy or not busy.
            /// </summary>
            /// <param name="busy">if set to <c>true</c> the application is now busy.</param>
            private static void DoSetBusyState(bool busy)
            {
                if (busy != _isBusy)
                {
                    _isBusy = busy;
                    Mouse.OverrideCursor = busy ? Cursors.Wait : null;

                    if (_isBusy)
                    {
                        new DispatcherTimer(TimeSpan.FromSeconds(0), DispatcherPriority.ApplicationIdle, DoSetBusyStateClearCursor, Application.Current.Dispatcher);
                    }
                }
            }

            /// <summary>
            /// Handles the Tick event of the dispatcherTimer control.
            /// </summary>
            /// <param name="sender">The source of the event.</param>
            /// <param name="e">The <see cref="System.EventArgs"/> instance containing the event data.</param>
            private static void DoSetBusyStateClearCursor(object sender, EventArgs e)
            {
                DispatcherTimer dispatcherTimer = sender as DispatcherTimer;
                if (dispatcherTimer != null)
                {
                    DoSetBusyState(false);
                    dispatcherTimer.Stop();
                }
            }

        #endregion



        #region WPF DoEvents


            /// <summary>
            /// Processes all UI messages currently in the message queue.
            /// </summary>
            public static void DoEvents()
            {
                // DEBUG CODE:
                //Debug.Print("App.DoEvents()");

                // Create new nested message pump.
                DispatcherFrame nestedFrame = new DispatcherFrame();

                // Dispatch a callback to the current message queue, when getting called,
                // this callback will end the nested message loop.
                // note that the priority of this callback should be lower than the that of UI event messages.
                DispatcherOperation exitOperation = Dispatcher.CurrentDispatcher.BeginInvoke(
                    priority: DispatcherPriority.Background, 
                    method: DoEventsCallback, 
                    arg: nestedFrame
                );

                // pump the nested message loop, the nested message loop will
                // immediately process the messages left inside the message queue.
                Dispatcher.PushFrame(nestedFrame);

                // If the "exitFrame" callback doesn't get finished, Abort it.
                if (exitOperation.Status != DispatcherOperationStatus.Completed)
                {
                    exitOperation.Abort();
                }
            }

            private static DispatcherOperationCallback _doEventsCallback;

            private static DispatcherOperationCallback DoEventsCallback
            {
                get { return _doEventsCallback ?? (_doEventsCallback = new DispatcherOperationCallback(DoEventsExitFrame)); }
            }


            private static Object DoEventsExitFrame(Object state)
            {
                DispatcherFrame frame = (DispatcherFrame)state;

                // Exit the nested message loop.
                frame.Continue = false;
                return null;
            }

        #endregion
    }
}
