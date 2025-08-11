using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Scripts
{
    public static class ProcessScripts
    {
        public enum TypeMakeUp
        {
            Eyeshadow,
            Blush,
            Lipstick
        }

        public static void SetAlpha(Image image, float value)
        {
            Color c = image.color;
            c.a = value;
            image.color = c;
        }

        public static void SetAlpha(Image image1, Image image2, float value)
        {
            Color c1 = image1.color;
            Color c2 = image2.color;
            c1.a = value;
            c2.a = value;
            image1.color = c1;
            image2.color = c2;
        }

        public static Sprite Load(TypeMakeUp type, string color, string suffix)
        {
            return Resources.Load<Sprite>($"/MaterialsForGame/ТЗ Unity developer/Макияж/Тени/eyeshadow_{color}{suffix}");
        }
    }
}
