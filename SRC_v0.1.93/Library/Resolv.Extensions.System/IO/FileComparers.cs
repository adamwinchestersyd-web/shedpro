using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace Resolv.Extensions.System.IO
{
    // TODO: Add base class with common code for comparing files (such as casts to FileInfo)

    public class FileCreationDateComparer : IComparer<FileInfo>, IComparer
    {
        // TODO: Add constructor with direction argument (Ascending/Descending)

        public int Compare(object x, object y)
        {
            FileInfo oFileX = (FileInfo)x;
            FileInfo oFileY = (FileInfo)y;

            return Compare(oFileX, oFileY);
        }


        public int Compare(FileInfo x, FileInfo y)
        {
            return DateTime.Compare(x.CreationTimeUtc, y.CreationTimeUtc);
        }
    }

    public class FileModificationDateComparer : IComparer<FileInfo>, IComparer
    {
        // TODO: Add constructor with direction argument (Ascending/Descending)

        public int Compare(object x, object y)
        {
            FileInfo oFileX = (FileInfo)x;
            FileInfo oFileY = (FileInfo)y;

            return Compare(oFileX, oFileY);
        }


        public int Compare(FileInfo x, FileInfo y)
        {
            return DateTime.Compare(x.LastWriteTimeUtc, y.LastWriteTimeUtc);
        }
    }
}
