using System.Collections.Generic;
using UnityEngine;

namespace Roguelite.Prototype
{
    public static class PixelSpriteFactory
    {
        public const int PixelsPerUnit = 16;

        private static readonly Dictionary<string, Sprite> Cache = new Dictionary<string, Sprite>();
        private static Material _unlitSpriteMaterial;

        public static Material UnlitSpriteMaterial
        {
            get
            {
                if (_unlitSpriteMaterial == null)
                {
                    Shader shader = Shader.Find("Universal Render Pipeline/2D/Sprite-Unlit-Default");
                    if (shader == null)
                    {
                        shader = Shader.Find("Sprites/Default");
                    }

                    _unlitSpriteMaterial = new Material(shader);
                }

                return _unlitSpriteMaterial;
            }
        }

        public static Sprite GetPlayerSprite()
        {
            const string key = "player";
            if (Cache.TryGetValue(key, out Sprite cached) && cached != null)
            {
                return cached;
            }

            Sprite resourceSprite = Resources.Load<Sprite>("Sprites/Player_Chibi");
            if (resourceSprite != null)
            {
                Cache[key] = resourceSprite;
                return resourceSprite;
            }

            string[] pattern =
            {
                "......oooo......",
                ".....oCCCCo.....",
                "....oCWWWWCo....",
                "....oCBBBWCo....",
                ".....oCCCCo.....",
                "....ooSSSSoo....",
                "...oSSDDDDSSo...",
                "..oSSDDDDDDSSo..",
                "..oSDDDWWDDDSO..",
                "...oDDDDDDDDo...",
                "...oDDDoDDDo....",
                "....oDDo.oDDo...",
                "....oDDo.oDDo...",
                "....oBBo.oBBo...",
                ".....oo...oo....",
                "................"
            };

            var palette = new Dictionary<char, Color>
            {
                { 'o', new Color(0.08f, 0.09f, 0.14f, 1f) },
                { 'C', new Color(0.18f, 0.28f, 0.45f, 1f) },
                { 'W', new Color(0.95f, 0.97f, 1.00f, 1f) },
                { 'B', new Color(0.25f, 0.92f, 1.00f, 1f) },
                { 'S', new Color(0.15f, 0.78f, 0.95f, 1f) },
                { 'D', new Color(0.16f, 0.20f, 0.30f, 1f) },
                { 'O', new Color(1.00f, 0.80f, 0.25f, 1f) }
            };

            Sprite sprite = CreateFromPattern(pattern, palette, PixelsPerUnit);
            Cache[key] = sprite;
            return sprite;
        }

        public static Sprite GetPlayerWalkSprite()
        {
            return LoadPlayerPoseOrFallback("player_walk", "Sprites/Player_Chibi_Walk");
        }

        public static Sprite GetPlayerDashSprite()
        {
            return LoadPlayerPoseOrFallback("player_dash", "Sprites/Player_Chibi_Dash");
        }

        public static Sprite GetPlayerAttackSprite()
        {
            return LoadPlayerPoseOrFallback("player_attack", "Sprites/Player_Chibi_Attack");
        }

        private static Sprite LoadPlayerPoseOrFallback(string cacheKey, string resourcePath)
        {
            if (Cache.TryGetValue(cacheKey, out Sprite cached) && cached != null)
            {
                return cached;
            }

            Sprite loaded = Resources.Load<Sprite>(resourcePath);
            Sprite resolved = loaded != null ? loaded : GetPlayerSprite();
            Cache[cacheKey] = resolved;
            return resolved;
        }

        public static Sprite GetChaserSprite()
        {
            const string key = "enemy_chaser";
            if (Cache.TryGetValue(key, out Sprite cached) && cached != null)
            {
                return cached;
            }

            string[] pattern =
            {
                "................",
                ".....oooooo.....",
                "...ooRRRRRRoo...",
                "..oRRrrrrrrRRo..",
                ".oRRrrrrrrrrRRo.",
                ".oRrrYYrrYYrrRo.",
                ".oRrrYKrrYKrrRo.",
                ".oRrrrrrrrrrrRo.",
                ".oRRrrKKKKrrRRo.",
                "..oRRrrrrrrRRo..",
                "..oDRRRRRRRRDoo.",
                "..oDDooDDooDDo..",
                "...oo..oo..oo...",
                "................",
                "................",
                "................"
            };

            var palette = new Dictionary<char, Color>
            {
                { 'o', new Color(0.14f, 0.04f, 0.06f, 1f) },
                { 'R', new Color(0.75f, 0.16f, 0.22f, 1f) },
                { 'r', new Color(0.95f, 0.28f, 0.32f, 1f) },
                { 'D', new Color(0.50f, 0.10f, 0.16f, 1f) },
                { 'Y', new Color(1.00f, 0.92f, 0.30f, 1f) },
                { 'K', new Color(0.12f, 0.04f, 0.06f, 1f) }
            };

            Sprite sprite = CreateFromPattern(pattern, palette, PixelsPerUnit);
            Cache[key] = sprite;
            return sprite;
        }

        public static Sprite GetChargerSprite()
        {
            const string key = "enemy_charger";
            if (Cache.TryGetValue(key, out Sprite cached) && cached != null)
            {
                return cached;
            }

            string[] pattern =
            {
                "..oo........oo..",
                ".oMMo......oMMo.",
                ".oMMMo....oMMMo.",
                "..oMMoo..ooMMo..",
                "..oPPPPPPPPPPo..",
                ".oPPppppppppPPo.",
                "oPPppOOppOOppPPo",
                "oPPppOKppOKppPPo",
                ".oPPppppppppPPo.",
                "..oPPppWWppPPo..",
                "...oPPPPPPPPo...",
                "....oPPooPPo....",
                "...oPPo..oPPo...",
                "....oo....oo....",
                "................",
                "................"
            };

            var palette = new Dictionary<char, Color>
            {
                { 'o', new Color(0.12f, 0.04f, 0.16f, 1f) },
                { 'M', new Color(0.95f, 0.35f, 0.78f, 1f) },
                { 'P', new Color(0.55f, 0.14f, 0.68f, 1f) },
                { 'p', new Color(0.75f, 0.26f, 0.85f, 1f) },
                { 'O', new Color(1.00f, 0.60f, 0.15f, 1f) },
                { 'K', new Color(0.10f, 0.02f, 0.10f, 1f) },
                { 'W', new Color(1.00f, 0.95f, 0.95f, 1f) }
            };

            Sprite sprite = CreateFromPattern(pattern, palette, PixelsPerUnit);
            Cache[key] = sprite;
            return sprite;
        }

        public static Sprite GetAutoProjectileSprite()
        {
            const string key = "proj_auto";
            if (Cache.TryGetValue(key, out Sprite cached) && cached != null)
            {
                return cached;
            }

            string[] pattern =
            {
                "...CC...",
                "..CWWC..",
                ".CWWWWC.",
                "CWWBBWWC",
                "CWWBBWWC",
                ".CWWWWC.",
                "..CWWC..",
                "...CC..."
            };

            var palette = new Dictionary<char, Color>
            {
                { 'C', new Color(0.15f, 0.82f, 1.00f, 1f) },
                { 'W', new Color(0.92f, 0.99f, 1.00f, 1f) },
                { 'B', new Color(0.45f, 0.95f, 1.00f, 1f) }
            };

            Sprite sprite = CreateFromPattern(pattern, palette, PixelsPerUnit);
            Cache[key] = sprite;
            return sprite;
        }

        public static Sprite GetFinisherProjectileSprite()
        {
            const string key = "proj_finisher";
            if (Cache.TryGetValue(key, out Sprite cached) && cached != null)
            {
                return cached;
            }

            string[] pattern =
            {
                "....OO....",
                "...OYYO...",
                "..OYYYYO..",
                ".OYYWWYYO.",
                "OYYWWWWYYO",
                "OYYWWWWYYO",
                ".OYYWWYYO.",
                "..OYYYYO..",
                "...OYYO...",
                "....OO...."
            };

            var palette = new Dictionary<char, Color>
            {
                { 'O', new Color(1.00f, 0.45f, 0.10f, 1f) },
                { 'Y', new Color(1.00f, 0.85f, 0.25f, 1f) },
                { 'W', new Color(1.00f, 0.99f, 0.90f, 1f) }
            };

            Sprite sprite = CreateFromPattern(pattern, palette, PixelsPerUnit);
            Cache[key] = sprite;
            return sprite;
        }

        public static Sprite GetExpGemSprite()
        {
            const string key = "exp_gem";
            if (Cache.TryGetValue(key, out Sprite cached) && cached != null)
            {
                return cached;
            }

            string[] pattern =
            {
                "...oo...",
                "..oGGo..",
                ".oGLLGo.",
                "oGLWWLGo",
                "oGLLLLGo",
                ".oGDDGo.",
                "..oDDo..",
                "...oo..."
            };

            var palette = new Dictionary<char, Color>
            {
                { 'o', new Color(0.04f, 0.18f, 0.12f, 1f) },
                { 'G', new Color(0.15f, 0.85f, 0.45f, 1f) },
                { 'L', new Color(0.45f, 1.00f, 0.65f, 1f) },
                { 'W', new Color(0.92f, 1.00f, 0.95f, 1f) },
                { 'D', new Color(0.08f, 0.55f, 0.30f, 1f) }
            };

            Sprite sprite = CreateFromPattern(pattern, palette, PixelsPerUnit);
            Cache[key] = sprite;
            return sprite;
        }

        public static Sprite GetSlashArcSprite()
        {
            const string key = "slash_arc";
            if (Cache.TryGetValue(key, out Sprite cached) && cached != null)
            {
                return cached;
            }

            const int size = 32;
            Texture2D tex = CreatePixelTexture(size, size);
            Vector2 center = new Vector2((size - 1) * 0.5f, (size - 1) * 0.5f);

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    Vector2 delta = new Vector2(x, y) - center;
                    float dist = delta.magnitude;
                    float angle = Mathf.Atan2(delta.y, delta.x) * Mathf.Rad2Deg;

                    bool inArc = dist >= 9.5f && dist <= 15.2f && Mathf.Abs(angle) <= 78f;
                    if (!inArc)
                    {
                        tex.SetPixel(x, y, Color.clear);
                        continue;
                    }

                    float edgeFactor = 1f - Mathf.Abs(angle) / 78f;
                    if (dist >= 12.2f && dist <= 14.3f)
                    {
                        tex.SetPixel(x, y, new Color(1.00f, 0.98f, 0.85f, Mathf.Clamp01(0.4f + edgeFactor)));
                    }
                    else
                    {
                        tex.SetPixel(x, y, new Color(1.00f, 0.70f, 0.18f, Mathf.Clamp01(0.25f + edgeFactor * 0.75f)));
                    }
                }
            }

            tex.Apply();
            Sprite sprite = Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), PixelsPerUnit);
            Cache[key] = sprite;
            return sprite;
        }

        public static Sprite GetShadowSprite()
        {
            const string key = "pixel_shadow";
            if (Cache.TryGetValue(key, out Sprite cached) && cached != null)
            {
                return cached;
            }

            string[] pattern =
            {
                "...ssssss...",
                ".ssSSSSSSss.",
                "sSSSSSSSSSSs",
                "sSSSSSSSSSSs",
                ".ssSSSSSSss.",
                "...ssssss..."
            };

            var palette = new Dictionary<char, Color>
            {
                { 's', new Color(0f, 0f, 0f, 0.22f) },
                { 'S', new Color(0f, 0f, 0f, 0.42f) }
            };

            Sprite sprite = CreateFromPattern(pattern, palette, PixelsPerUnit);
            Cache[key] = sprite;
            return sprite;
        }

        public const int GroundTileVariantCount = 4;

        /// <summary>
        /// 초원 바닥 타일. variant: 0 = 잔디, 1 = 풀 덤불, 2 = 꽃, 3 = 자갈
        /// </summary>
        public static Sprite GetGroundTileSprite(int variant)
        {
            string key = $"ground_tile_{variant}";
            if (Cache.TryGetValue(key, out Sprite cached) && cached != null)
            {
                return cached;
            }

            const int size = 32;
            Texture2D tex = CreatePixelTexture(size, size);
            tex.wrapMode = TextureWrapMode.Repeat;

            Color baseColor = new Color(0.18f, 0.32f, 0.23f, 1f);
            Color darkColor = new Color(0.16f, 0.29f, 0.22f, 1f);
            Color lightColor = new Color(0.21f, 0.36f, 0.25f, 1f);
            Color bladeColor = new Color(0.28f, 0.46f, 0.28f, 1f);

            var random = new System.Random(1234 + variant);
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    int roll = random.Next(100);
                    tex.SetPixel(x, y, roll < 7 ? darkColor : (roll < 12 ? lightColor : baseColor));
                }
            }

            // 모든 장식은 타일 경계 안쪽에만 찍어 이음새가 생기지 않게 한다.
            DrawGrassTuft(tex, 6, 7, bladeColor);
            DrawGrassTuft(tex, 22, 21, bladeColor);

            if (variant == 1)
            {
                DrawGrassTuft(tex, 18, 6, bladeColor);
                DrawGrassTuft(tex, 9, 22, bladeColor);
                DrawGrassTuft(tex, 13, 18, bladeColor);
            }
            else if (variant == 2)
            {
                DrawFlower(tex, 20, 9, new Color(0.86f, 0.80f, 0.45f, 1f));
                DrawFlower(tex, 9, 23, new Color(0.72f, 0.70f, 0.86f, 1f));
            }
            else if (variant == 3)
            {
                DrawPebble(tex, 17, 12);
                DrawPebble(tex, 8, 24);
            }

            tex.Apply();
            Sprite sprite = Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), PixelsPerUnit);
            Cache[key] = sprite;
            return sprite;
        }

        private static void DrawGrassTuft(Texture2D tex, int x, int y, Color color)
        {
            tex.SetPixel(x, y, color);
            tex.SetPixel(x - 1, y + 1, color);
            tex.SetPixel(x + 2, y, color);
            tex.SetPixel(x + 2, y + 1, color);
            tex.SetPixel(x + 3, y + 2, color);
        }

        private static void DrawFlower(Texture2D tex, int x, int y, Color petalColor)
        {
            tex.SetPixel(x - 1, y, petalColor);
            tex.SetPixel(x + 1, y, petalColor);
            tex.SetPixel(x, y - 1, petalColor);
            tex.SetPixel(x, y + 1, petalColor);
            tex.SetPixel(x, y, new Color(0.80f, 0.55f, 0.25f, 1f));
        }

        private static void DrawPebble(Texture2D tex, int x, int y)
        {
            Color top = new Color(0.45f, 0.48f, 0.44f, 1f);
            Color shade = new Color(0.30f, 0.33f, 0.31f, 1f);
            tex.SetPixel(x, y + 1, top);
            tex.SetPixel(x + 1, y + 1, top);
            tex.SetPixel(x, y, shade);
            tex.SetPixel(x + 1, y, shade);
            tex.SetPixel(x + 2, y, shade);
        }

        private static Sprite CreateFromPattern(string[] pattern, Dictionary<char, Color> palette, int ppu)
        {
            int height = pattern.Length;
            int width = pattern[0].Length;
            Texture2D tex = CreatePixelTexture(width, height);

            for (int y = 0; y < height; y++)
            {
                string row = pattern[height - 1 - y];
                for (int x = 0; x < width; x++)
                {
                    char symbol = x < row.Length ? row[x] : '.';
                    if (palette.TryGetValue(symbol, out Color color))
                    {
                        tex.SetPixel(x, y, color);
                    }
                    else
                    {
                        tex.SetPixel(x, y, Color.clear);
                    }
                }
            }

            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, width, height), new Vector2(0.5f, 0.5f), ppu);
        }

        private static Texture2D CreatePixelTexture(int width, int height)
        {
            var tex = new Texture2D(width, height, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Point,
                wrapMode = TextureWrapMode.Clamp,
                anisoLevel = 0
            };
            return tex;
        }
    }
}
