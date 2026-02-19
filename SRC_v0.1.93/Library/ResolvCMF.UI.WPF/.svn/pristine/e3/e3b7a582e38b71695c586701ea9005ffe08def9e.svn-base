using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using Resolv.CMF.AccessControl;
using Resolv.CMF.Entities;
using Resolv.CMF.UI;

namespace Resolv.CMF.UI.WPF.AccessControl
{
    /// <summary>
    /// Interaction logic for EffectivePermissionsViewer.xaml
    /// </summary>
    public partial class EffectivePermissionsViewer : UserControl, ICMFViewer
    {
        private ISecurableObject _target;


        public EffectivePermissionsViewer()
        {
            InitializeComponent();
        }

        private void cboSubject_SelectedEntityChanged(object sender, EventArgs e)
        {
            this.Refresh();


        }


        public void Refresh()
        {
            var subject = this.cboSubject.SelectedEntity as Subject;
            var subjectTitle = (subject != null) ? subject.Title : "(nothing selected)";

            var target = this.Target;
            var targetTitle = target != null ? target.AclTargetTitle : "(no target object selected)";

            // Refresh effective permissions
            StringBuilder result = new StringBuilder();
            result.AppendFormat("Permissions for: {0}\r\n", subjectTitle);
            result.AppendFormat("Granted on: {0}\r\n", targetTitle);

            result.AppendLine("================================================================================");
            

            if (target != null)
            {
                AppendEffectivePermissionsText(
                    result, 
                    "EFFECTIVE PERMISSIONS ON THIS OBJECT:", 
                    this.Environment.EffectivePermissions.GetEffectivePermissions(target, subject)
                );
                result.AppendLine();


                result.AppendLine("================================================================================");
                result.AppendLine("EFFECTIVE PERMISSIONS AVAILABLE TO CHILDREN:");
                result.AppendLine();

                // Iterate over available child paths, specifying which permissions 
                // are available to what types of objects
                int pathIds = AclPath.GetPathIds(target.AclChildPathTypes);
                for (int bitIndex = 0; bitIndex < 32; bitIndex++)
                {
                    int pathId = 1 << bitIndex;
                    if ((pathIds & pathId) == 0)
                        continue;

                    var path = this.Environment.AclPaths[new AclPathId(this.Environment.System, pathId)];
                    AppendEffectivePermissionsText(
                        result, 
                        String.Format("Permissions inheritable by {0}:",path.LabelDown), 
                        this.Environment.EffectivePermissions.GetCombinedPermissions(target, subject, pathId)
                    );
                    result.AppendLine();
                }

                result.AppendLine("================================================================================");
                result.AppendLine("EFFECTIVE PERMISSIONS SOURCES:");
                result.AppendLine();

                var permissionsModel = this.Environment.EffectivePermissions.GetPermissionsModel(target, subject);
                AppendPermissionsModelText(result, permissionsModel);

            }

            // Output
            this.txtPermissions.Text = result.ToString();
        }


        private void AppendPermissionsModelText(StringBuilder result, PermissionsModelItem model)
        {
            string indent = new string('\t', model.ParentLevel);


            // STEP 1: Append Link
            if (model.ParentLevel > 0)
            {
                var sourcePaths = AclPath.GetAclPaths(this.Environment, model.TargetAclPathsFilter);
                if (sourcePaths.Count > 0)
                {
                    if (sourcePaths.Count == 1)
                    {
                        result.Append(indent);
                        result.AppendFormat("INHERITED VIA: {0} ...\r\n", sourcePaths[0].LabelUp);    
                    } 
                    else
                    {
                        result.Append(indent);
                        result.Append("INHERITED VIA:\r\n");

                        foreach (var sourcePath in sourcePaths)
                        {
                            result.Append(indent);
                            result.Append("* ");
                            result.Append(sourcePath.LabelUp);
                            result.Append("\r\n");
                        }
                  
                    }
                }
            } else
            {
                result.Append(indent);
                result.Append("TARGET OBJECT\r\n");
            }


            // STEP 1: Append Name of Target
                result.Append(indent);
                result.Append("+------------------------------------------------------------------------------+\r\n");


                //if (model.ParentLevel > 0)
                //{
                //    var sourcePaths = AclPath.GetAclPaths(this.Environment, model.TargetAclPathsFilter);
                //    if (sourcePaths.Count > 0)
                //    {
                //        StringBuilder sourcePathsLabels = new StringBuilder();
                //        int sourcePathCount = 0;
                //        foreach (var sourcePath in sourcePaths)
                //        {
                //            if (sourcePathCount > 0)
                //                sourcePathsLabels.Append(", ");

                //            sourcePathsLabels.Append(sourcePath.LabelUp);
                //        }

                //        result.Append(indent);
                //        result.AppendFormat("| Via: {0,-72}|\r\n", sourcePathsLabels.ToString());
                //    }
                //}

                result.Append(indent);
                result.AppendFormat("| Object: {0,-69}|\r\n", model.TargetTitle);


                result.Append(indent);
                result.AppendFormat("| Owned By: {0,-67}|\r\n", Entity.GetTitleOrName(model.Target.Owner));

            // STEP 2: Append permissions directly assigned
                result.Append(indent);
                result.Append("| - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -|\r\n");

                if (model.TargetAclEntries.Count > 0)
                {
                    result.Append(indent);
                    result.AppendFormat("| Object Permissions Applicable to {0,-44}|\r\n", model.SubjectTitle);

                    result.Append(indent);
                    result.Append("|                                                                              |\r\n");

                    int aclEntryCount = 0;
                    foreach (var aclEntry in model.TargetAclEntries)
                    {
                        var permissionsGranted = aclEntry.PermissionsGranted;
                        var permissionsDenied = aclEntry.PermissionsDenied;

                        int maxPermissionCount = Math.Max(permissionsGranted.Count, permissionsDenied.Count);
                        if (maxPermissionCount == 0)
                            continue;

                        if (aclEntryCount > 0)
                        {
                            // Separator between ACL Entries
                            result.Append(indent);
                            result.Append("|                                                                              |\r\n");

                            //result.Append(indent);
                            //result.Append("| - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -|\r\n");
                        }

                        result.Append(indent);
                        result.AppendFormat("| >> {0,-74}|\r\n", aclEntry.Subject.GetTitleOrName());

                        result.Append(indent);
                        result.AppendFormat("|    {0,-36}  {1,-36}|\r\n", "PERMISSIONS GRANTED", "PERMISSIONS DENIED");

                        for (int i = 0; i < maxPermissionCount; i++)
                        {
                            string permGranted = (i < permissionsGranted.Count) ? permissionsGranted[i].Title : "";
                            string permDenied = (i < permissionsDenied.Count) ? permissionsDenied[i].Title : "";

                            result.Append(indent);
                            result.AppendFormat("|    {0,-36}  {1,-36}|\r\n", permGranted, permDenied);
                        }

                        aclEntryCount++;
                    }
                }
                else
                {
                    result.Append(indent);
                    result.AppendFormat("| No Object Permissions Applicable to {0,-41}|\r\n", model.SubjectTitle);
                }


            // STEP 3: Append inheritance paths
                var paths = AclPath.GetAclPaths(this.Environment, model.InheritedAclPathsFilter);

                if (paths.Count > 0)
                {
                    result.Append(indent);
                    result.Append("| - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -|\r\n");

                    result.Append(indent);
                    result.Append("| Further Permissions Inherited From:                                          |\r\n");

                    foreach (var path in paths)
                    {
                        result.Append(indent);
                        result.AppendFormat("| * {0,-75}|\r\n", path.LabelUp);
                    }
                }

            // STEP 4: Close Target "Box"
                result.Append(indent);
                result.Append("+------------------------------------------------------------------------------+\r\n");
                result.AppendLine();

            // STEP 4: Recurse into parents
                foreach (var parentModel in model.InheritedPermissions)
                {
                    AppendPermissionsModelText(result, parentModel);
                }
        }



        private void AppendEffectivePermissionsText(StringBuilder result, string title, PermissionSet permissionsGranted)
        {
            result.AppendLine(title);

            foreach (var permission in permissionsGranted)
            {
                result.Append("* ");
                result.Append(permission.Title);
                result.Append("\r\n");
            }
        }


        public ISecurableObject Target
        {
            get { return _target; }
            set
            {
                if (_target == value)
                    return;

                _target = value;

                this.Environment = (_target != null) ? _target.Environment : null;

                //var targetObject = _target as CMFObject;
            }
        }


        public CMFEnvironment Environment
        {
            get { return (this.cboSubject != null) ? this.cboSubject.Environment : null; }
            set
            {
                if (this.cboSubject.Environment == value)
                    return;

                if (_target != null && _target.Environment != value)
                {
                    this.Target = null;
                }

                this.cboSubject.Environment = value;
                this.Refresh();
            }
        }

        public bool EnvironmentDisposeOnClose
        {
            get { return this.cboSubject.EnvironmentDisposeOnClose; }
            set { this.cboSubject.EnvironmentDisposeOnClose = value; }
        }

        public bool EnvironmentDisposeOnCloseIsSupported
        {
            get { return this.cboSubject.EnvironmentDisposeOnCloseIsSupported; }
        }

        public bool CMFViewerClose(bool forceClose)
        {
            return this.cboSubject.CMFViewerClose(forceClose);
        }


    }
}
