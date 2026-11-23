//
// Copyright 2020 Electronic Arts Inc.
//
// The Command & Conquer Map Editor and corresponding source code is free
// software: you can redistribute it and/or modify it under the terms of
// the GNU General Public License as published by the Free Software Foundation,
// either version 3 of the License, or (at your option) any later version.
//
// The Command & Conquer Map Editor and corresponding source code is distributed
// in the hope that it will be useful, but with permitted additional restrictions
// under Section 7 of the GPL. See the GNU General Public License in LICENSE.TXT
// distributed with this program. You should have received a copy of the
// GNU General Public License along with permitted additional restrictions
// with this program. If not, see https://github.com/electronicarts/CnC_Remastered_Collection
using MobiusEditor.Interface;
using MobiusEditor.Render;
using MobiusEditor.Utility;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Linq;

namespace MobiusEditor.Model
{
    [Flags]
    public enum SmudgeTypeFlag
    {
        None = 0,
        /// <summary>This smudge type can be used as 4-wide bib automatically added under a building.</summary>
        Bib1 = 1 << 0,
        /// <summary>This smudge type can be used as 3-wide bib automatically added under a building.</summary>
        Bib2 = 1 << 1,
        /// <summary>This smudge type can be used as 2-wide bib automatically added under a building.</summary>
        Bib3 = 1 << 2,
    }

    [DebuggerDisplay("{Name}")]
    public class SmudgeType : IBrowsableType
    {
        public int ID { get; private set; }
        public string Name { get; private set; }
        public string DisplayName { get; private set; }
        public bool ExistsInTheater { get; private set; }
        public Size Size { get; set; }
        public int Icons { get; set; }
        public SmudgeTypeFlag Flags { get; private set; }
        public bool IsMultiCell => Icons == 1 && (Size.Width > 0 || Size.Height > 0);
        public Bitmap Thumbnail { get; set; }
        private string nameId;


        public SmudgeType(int id, string name, string textId, Size size, int icons, SmudgeTypeFlag flags)
        {
            ID = id;
            Name = name;
            nameId = textId;
            Size = size;
            Icons = icons;
            Flags = flags;
        }

        public SmudgeType(int id, string name, string textId)
            : this(id, name, textId, new Size(1, 1), 1, SmudgeTypeFlag.None)
        {
        }

        public SmudgeType(int id, string name, string textId, int icons)
            : this(id, name, textId, new Size(1, 1), icons, SmudgeTypeFlag.None)
        {
        }

        public SmudgeType(int id, string name, string textId, Size size, SmudgeTypeFlag flags)
            : this(id, name, textId, size, 1, flags)
        {
        }

        public SmudgeType(int id, string name, string textId, Size size)
            : this(id, name, textId, size, SmudgeTypeFlag.None)
        {
        }

        public override bool Equals(object obj)
        {
            if (obj is SmudgeType sm)
            {
                return ReferenceEquals(this, sm) || (ID == sm.ID && Name == sm.Name && Flags == sm.Flags && Size == sm.Size && Icons == sm.Icons);
            }
            else if (obj is sbyte sb)
            {
                return ID == sb;
            }
            else if (obj is byte b)
            {
                return ID == b;
            }
            else if (obj is int i)
            {
                return ID == i;
            }
            else if (obj is string)
            {
                return string.Equals(Name, obj as string, StringComparison.OrdinalIgnoreCase);
            }
            return base.Equals(obj);
        }

        public override int GetHashCode()
        {
            return ID.GetHashCode();
        }

        public override string ToString()
        {
            return Name;
        }

        public void InitDisplayName()
        {
            DisplayName = !String.IsNullOrEmpty(nameId) && !String.IsNullOrEmpty(Globals.TheGameTextManager[nameId])
                ? Globals.TheGameTextManager[nameId] + " (" + Name.ToUpperInvariant() + ")"
                : Name.ToUpperInvariant();
        }

        public void Init(TheaterType theater)
        {
            InitDisplayName();
            // Only evaluate classic tiles, to prevent Interior theater from showing smudge entries.
            ExistsInTheater = Globals.TheArchiveManager.ClassicFileExists(Name + "." + theater.ClassicExtension);
            var tileSize = Globals.PreviewTileSize;
            Bitmap oldImage = Thumbnail;
            Bitmap th = new Bitmap(Size.Width * Globals.PreviewTileSize.Width, Size.Height * Globals.PreviewTileSize.Height);
            th.SetResolution(96, 96);
            int icon = 0;
            using (ShapeCacheManager cm = new ShapeCacheManager())
            using (Graphics g = Graphics.FromImage(th))
            {
                bool isSmooth = Globals.PreviewSmoothScale;
                MapRenderer.SetRenderSettings(g, isSmooth);
                for (int y = 0; y < Size.Height; ++y)
                {
                    for (int x = 0; x < Size.Width; ++x)
                    {
                        Smudge mockSmudge = new Smudge(this) { Icon = icon++ };
                        MapRenderer.RenderSmudge(new Point(x, y), Globals.PreviewTileSize, Globals.PreviewTileScale, mockSmudge, isSmooth, cm).Item2(g);
                    }
                }
            }
            Thumbnail = th;
            if (oldImage != null)
            {
                try { oldImage.Dispose(); }
                catch { /* ignore */ }
            }
        }

        public static SmudgeType GetBib(IEnumerable<SmudgeType> SmudgeTypes, int width)
        {
            switch (width)
            {
                case 2:
                    return SmudgeTypes.Where(t => t.Flags == SmudgeTypeFlag.Bib3).FirstOrDefault();
                case 3:
                    return SmudgeTypes.Where(t => t.Flags == SmudgeTypeFlag.Bib2).FirstOrDefault();
                case 4:
                    return SmudgeTypes.Where(t => t.Flags == SmudgeTypeFlag.Bib1).FirstOrDefault();
                default:
                    return null;
            }
        }

        public void Reset()
        {
            Bitmap oldImage = Thumbnail;
            Thumbnail = null;
            ExistsInTheater = false;
            if (oldImage != null)
            {
                try { oldImage.Dispose(); }
                catch { /* ignore */ }
            }
        }
    }
}
