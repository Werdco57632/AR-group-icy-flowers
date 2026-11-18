using UnityEngine;

namespace IcyFlowers.Gestures
{
    // Uses the team's wind drawing plus a small procedural spirit face.
    public sealed class GustVisual : MonoBehaviour
    {
        SpriteRenderer wind, face;
        Texture2D faceTexture;
        Sprite faceSprite;
        Vector3 windScale;

        public void Initialize(Sprite windSprite)
        {
            var windObject = new GameObject("Rising wind", typeof(SpriteRenderer));
            windObject.transform.SetParent(transform, false);
            windObject.layer = gameObject.layer;
            wind = windObject.GetComponent<SpriteRenderer>();
            wind.sprite = windSprite;
            wind.sortingOrder = 5;
            if (windSprite != null)
                windScale = new Vector3(1.8f / windSprite.bounds.size.x, 2.6f / windSprite.bounds.size.y, 1);
            else windScale = Vector3.one;

            var orb = new GameObject("Wind spirit", typeof(SpriteRenderer));
            orb.transform.SetParent(transform, false);
            orb.layer = gameObject.layer;
            face = orb.GetComponent<SpriteRenderer>();
            face.sortingOrder = 6;
            faceTexture = new Texture2D(64, 64, TextureFormat.RGBA32, false);
            faceTexture.name = "Wind spirit face (runtime)";
            faceTexture.hideFlags = HideFlags.DontSave;
            var pixels = new Color[64 * 64];
            for (int y = 0; y < 64; y++)
            for (int x = 0; x < 64; x++)
            {
                float px = (x - 31.5f) / 30f, py = (y - 31.5f) / 30f;
                float alpha = Mathf.Clamp01((1 - Mathf.Sqrt(px * px + py * py)) * 30);
                bool eye = Eye(px + .25f, py - .12f) || Eye(px - .25f, py - .12f);
                pixels[y * 64 + x] = eye ? new Color(.10f, .16f, .18f, alpha) : new Color(.97f, 1, 1, alpha);
            }
            faceTexture.SetPixels(pixels); faceTexture.Apply();
            faceSprite = Sprite.Create(faceTexture, new Rect(0, 0, 64, 64), new Vector2(.5f, .5f), 110);
            faceSprite.hideFlags = HideFlags.DontSave;
            face.sprite = faceSprite;
        }

        static bool Eye(float x, float y) => x * x / .009f + y * y / .04f < 1;

        public void Present(float progress)
        {
            float alpha = Mathf.Min(Mathf.Clamp01((progress + .025f) * 10), Mathf.Clamp01((1 - progress) * 5));
            wind.color = new Color(1, 1, 1, alpha * .9f);
            face.color = new Color(1, 1, 1, alpha);
            wind.transform.localPosition = new Vector3(0, -.85f + progress * .3f, -.04f);
            wind.transform.localScale = Vector3.Scale(windScale, new Vector3(1 + Mathf.Sin(progress * 20) * .05f, 1, 1));
            wind.transform.localRotation = Quaternion.Euler(0, 0, Mathf.Sin(progress * 15) * 5);
            face.transform.localPosition = new Vector3(Mathf.Sin(progress * 12) * .09f, -2.02f + progress * .3f, -.05f);
        }

        void OnDestroy()
        {
            if (faceSprite != null) Destroy(faceSprite);
            if (faceTexture != null) Destroy(faceTexture);
        }
    }
}
