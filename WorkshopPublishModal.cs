using ColossalFramework.PlatformServices;
using ColossalFramework.UI;
using System;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using UnityEngine;

namespace MyRoadBuilder
{
    public class WorkshopPublishModal : UIPanel
    {
        private UITextField titleBox, descBox;
        private UILabel modalStatus;
        private UITextureSprite thumbPreview;
        private string folderPath, previewPath;

        public static void Open(RoadDesignConfig cfg, UILabel parentStatus)
        {
            if (cfg.Lanes == null || cfg.Lanes.Count == 0) { parentStatus.text = "Error: Add at least 1 road component first!"; return; }

            string folder, thumb;
            RoadGenerator.ExportFilesForSteam(cfg, out folder, out thumb);

            UIView v = UIView.GetAView();
            WorkshopPublishModal modal = v.AddUIComponent(typeof(WorkshopPublishModal)) as WorkshopPublishModal;
            modal.Setup(cfg, folder, thumb);
            parentStatus.text = "Opened in-game Steam Workshop Publisher!";
        }

        private void Setup(RoadDesignConfig cfg, string folder, string thumb)
        {
            folderPath = folder; previewPath = thumb;
            backgroundSprite = "MenuPanel2"; color = new Color32(28, 34, 44, 250);
            width = 560f; height = 460f; canFocus = true; isInteractive = true;
            CenterToParent(); BringToFront();

            AddLbl("PUBLISH ROAD TO STEAM WORKSHOP", 18f, 14f, 1.0f);
            AddBtn("X", 516f, 10f, 30f, () => Destroy(gameObject));

            // Left side: Live Thumbnail Preview + Choose Custom Thumbnail button
            AddLbl("Workshop Thumbnail:", 18f, 52f, 0.85f);
            thumbPreview = AddUIComponent<UITextureSprite>();
            thumbPreview.width = 160f; thumbPreview.height = 160f;
            thumbPreview.relativePosition = new Vector3(18f, 76f);
            LoadThumbnailTexture(previewPath);

            UIButton pickThumbBtn = AddBtn("Change Thumbnail...", 18f, 244f, 160f, PickCustomThumbnail);
            pickThumbBtn.height = 30f;

            // Right side: Title & Description
            AddLbl("Workshop Title:", 194f, 52f, 0.85f);
            titleBox = AddTxt(cfg.Name, 194f, 76f, 348f, 28f);

            AddLbl("Workshop Description:", 194f, 114f, 0.85f);
            descBox = AddTxt(cfg.Description, 194f, 138f, 348f, 136f);
            descBox.multiline = true;

            AddLbl("Included Package: .crp Road Asset + Selected Workshop Thumbnail", 18f, 292f, 0.8f);
            modalStatus = AddLbl("Ready to publish directly to your Steam Workshop!", 18f, 318f, 0.82f);

            UIButton openFolderBtn = AddBtn("Open Export Folder", 18f, 356f, 254f, () => {
                try { Process.Start(new ProcessStartInfo { FileName = folderPath, UseShellExecute = true }); } catch { }
            });
            openFolderBtn.height = 36f;

            UIButton pubBtn = AddBtn("Publish to Steam Workshop", 284f, 356f, 258f, PublishNow);
            pubBtn.height = 36f;

            UIButton cancelBtn = AddBtn("Close", 18f, 404f, 524f, () => Destroy(gameObject));
            cancelBtn.height = 32f;
        }

        private void LoadThumbnailTexture(string path)
        {
            try
            {
                if (!File.Exists(path)) return;
                byte[] bytes = File.ReadAllBytes(path);
                Texture2D tex = new Texture2D(2, 2, TextureFormat.ARGB32, false);
                tex.LoadImage(bytes);
                thumbPreview.texture = tex;
            }
            catch { }
        }

        private void PickCustomThumbnail()
        {
            string picked = OpenWindowsFileDialog();
            if (!string.IsNullOrEmpty(picked) && File.Exists(picked))
            {
                previewPath = picked;
                LoadThumbnailTexture(previewPath);
                modalStatus.text = "Loaded custom thumbnail: " + Path.GetFileName(picked);
            }
        }

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
        private struct OpenFileName
        {
            public int lStructSize; public IntPtr hwndOwner; public IntPtr hInstance;
            public string lpstrFilter; public string lpstrCustomFilter; public int nMaxCustFilter;
            public int nFilterIndex; public string lpstrFile; public int nMaxFile;
            public string lpstrFileTitle; public int nMaxFileTitle; public string lpstrInitialDir;
            public string lpstrTitle; public int Flags; public short nFileOffset;
            public short nFileExtension; public string lpstrDefExt; public IntPtr lCustData;
            public IntPtr lpfnHook; public string lpTemplateName; public IntPtr pvReserved;
            public int dwReserved; public int flagsEx;
        }

        [DllImport("comdlg32.dll", SetLastError = true, CharSet = CharSet.Auto)]
        private static extern bool GetOpenFileName(ref OpenFileName ofn);

        private string OpenWindowsFileDialog()
        {
            OpenFileName ofn = new OpenFileName();
            ofn.lStructSize = Marshal.SizeOf(ofn);
            ofn.lpstrFilter = "Image Files (*.png;*.jpg)\0*.png;*.jpg\0All Files (*.*)\0*.*\0";
            ofn.lpstrFile = new string(new char[256]);
            ofn.nMaxFile = ofn.lpstrFile.Length;
            ofn.lpstrTitle = "Select Steam Workshop Thumbnail";
            ofn.Flags = 0x00080000 | 0x00001000 | 0x00000800;
            return GetOpenFileName(ref ofn) ? ofn.lpstrFile : null;
        }

        private void PublishNow()
        {
            if (!PlatformService.active) { modalStatus.text = "Steam client not detected - make sure Steam is running!"; return; }
            modalStatus.text = "Uploading road asset to Steam Workshop...";
            string title = titleBox.text, desc = descBox.text;
            string[] tags = new string[] { "Road" };

            Workshop.CreateItemResultHandler handler = null;
            handler = (CreateItemResult res, bool ioError) =>
            {
                PlatformService.workshop.eventCreateItem -= handler;
                if (ioError || res.publishedFileId == PublishedFileId.invalid) { modalStatus.text = "Steam upload failed - check Steam connection."; return; }
                InvokeUpdateItem(res.publishedFileId, title, desc, previewPath, folderPath, tags);
                modalStatus.text = "Published to Steam Workshop! (ID: " + res.publishedFileId.AsUInt64 + ")";
            };

            PlatformService.workshop.eventCreateItem += handler;
            InvokeCreateItem(255710u);
        }

        private void InvokeCreateItem(uint appId)
        {
            object ws = PlatformService.workshop;
            foreach (MethodInfo m in ws.GetType().GetMethods())
            {
                if (m.Name == "CreateItem" && m.GetParameters().Length == 2)
                {
                    ParameterInfo secondParam = (ParameterInfo)m.GetParameters().GetValue(1);
                    m.Invoke(ws, new object[] { appId, Enum.ToObject(secondParam.ParameterType, 0) });
                    return;
                }
            }
        }

        private void InvokeUpdateItem(PublishedFileId id, string title, string desc, string preview, string content, string[] tags)
        {
            object ws = PlatformService.workshop;
            foreach (MethodInfo m in ws.GetType().GetMethods())
            {
                if (m.Name == "UpdateItem")
                {
                    ParameterInfo[] p = m.GetParameters();
                    if (p.Length == 6) { m.Invoke(ws, new object[] { id, title, desc, preview, content, tags }); return; }
                    if (p.Length == 7)
                    {
                        ParameterInfo lastParam = (ParameterInfo)p.GetValue(6);
                        object vis = lastParam.ParameterType.IsEnum ? Enum.ToObject(lastParam.ParameterType, 0) : (object)"";
                        m.Invoke(ws, new object[] { id, title, desc, preview, content, tags, vis });
                        return;
                    }
                }
            }
        }

        private UILabel AddLbl(string txt, float x, float y, float s)
        {
            UILabel l = AddUIComponent<UILabel>(); l.text = txt; l.textScale = s; l.relativePosition = new Vector3(x, y); return l;
        }

        private UITextField AddTxt(string txt, float x, float y, float w, float h)
        {
            UITextField tf = AddUIComponent<UITextField>(); tf.text = txt; tf.width = w; tf.height = h;
            tf.padding = new RectOffset(8, 8, 8, 8); tf.normalBgSprite = "TextFieldPanel"; tf.focusedBgSprite = "TextFieldPanel";
            tf.builtinKeyNavigation = true; tf.isInteractive = true; tf.readOnly = false; tf.relativePosition = new Vector3(x, y); return tf;
        }

        private UIButton AddBtn(string txt, float x, float y, float w, System.Action fn)
        {
            UIButton b = AddUIComponent<UIButton>(); b.text = txt; b.width = w; b.height = 28f; b.textScale = 0.82f;
            b.normalBgSprite = "ButtonMenu"; b.hoveredBgSprite = "ButtonMenuHovered"; b.relativePosition = new Vector3(x, y);
            b.eventClick += (c, e) => fn(); return b;
        }
    }
}
