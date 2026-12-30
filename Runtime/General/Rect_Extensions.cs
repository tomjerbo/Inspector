using System.Runtime.CompilerServices;
using UnityEngine;

public static class Rect_Extensions {

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Rect reduce(this Rect rect, float amount) {
        rect.x += amount;
        rect.y += amount;
        rect.width -= amount * 2;
        rect.height -= amount * 2;
        return rect;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Rect reduce_x(this Rect rect, float amount) {
        rect.x += amount;
        rect.width -= amount * 2;
        return rect;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Rect reduce_y(this Rect rect, float amount) {
        rect.y += amount;
        rect.height -= amount * 2;
        return rect;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Rect extend(this Rect rect, float amount) {
        rect.width += amount * 2;
        rect.height += amount * 2;
        rect.x -= amount;
        rect.y -= amount;
        return rect;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Rect extend_left(this Rect rect, float amount) {
        rect.x -= amount;
        rect.width += amount;
        return rect;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Rect extend_right(this Rect rect, float amount) {
        rect.width += amount;
        return rect;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Rect extend_up(this Rect rect, float amount) {
        rect.y -= amount;
        rect.height += amount;
        return rect;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Rect extend_down(this Rect rect, float amount) {
        rect.height += amount;
        return rect;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Rect trim_horizontal(this Rect rect, float amount) {
        rect.x += amount * 0.5f;
        rect.width -= amount;
        return rect;
    }
    
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Rect trim_vertical(this Rect rect, float amount) {
        rect.y += amount * 0.5f;
        rect.height -= amount;
        return rect;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Rect trim_left(this Rect rect, float amount) {
        rect.x += amount;
        rect.width -= amount;
        return rect;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Rect trim_right(this Rect rect, float amount) {
        rect.width -= amount;
        return rect;
    }
    
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Rect trim_top(this Rect rect, float amount) {
        rect.y += amount;
        rect.height -= amount;
        return rect;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Rect trim_bottom(this Rect rect, float amount) {
        rect.height -= amount;
        return rect;
    }

    /// <summary>
    /// ratio is normalized, aka 0.0 - 1.0
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Rect scale_x(this Rect rect, float ratio) {
        rect.width *= ratio;
        return rect;
    }

    /// <summary>
    /// ratio is normalized, aka 0.0 - 1.0
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Rect scale_y(this Rect rect, float ratio) {
        rect.height *= ratio;
        return rect;
    }


    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Rect[] split_even_horizontal(this Rect rect, int splits, float spacing) {
        float[] split_size = new float[splits];
        float size = 1.0f / splits;
        for (int idx = 0; idx < splits; idx++) {
            split_size[idx] = size;
        }

        return split_horizontal_custom(rect, spacing, split_size);
    }
    
    // Not Tested
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Rect[] split_even_vertical(this Rect rect, int splits, float spacing) {
        float[] split_size = new float[splits];
        float size = 1.0f / splits;
        for (int idx = 0; idx < splits; idx++) {
            split_size[idx] = size;
        }

        return split_vertical_custom(rect, spacing, split_size);
    }


    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Rect[] split_horizontal_custom(this Rect rect, float spacing, params float[] split_ratios) {
        Rect[] result_rects = new Rect[split_ratios.Length];
        float x_offset = rect.x;
        for (int idx = 0; idx < split_ratios.Length; idx++) {
            float width = rect.width * split_ratios[idx];
            
            Rect split = new () {
                y = rect.y,
                height = rect.height,

                x = x_offset,
                width = width,
            };

            x_offset += width;
            
            if (idx == 0) {
                split = split.trim_right(spacing * 0.5f);
            }
            else if (idx == split_ratios.Length - 1) {
                split = split.trim_left(spacing * 0.5f);
            }
            else {
                split = split.trim_horizontal(spacing);
            }
            
            result_rects[idx] = split;
        }

        return result_rects;
    }
    
    
    /// <returns>X = position, Y = width</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector2[] calc_split_even_horizontal(float full_width, int splits, float spacing) {
        float[] split_size = new float[splits];
        float   size       = 1.0f / splits;
        for (int idx = 0; idx < splits; idx++) {
            split_size[idx] = size;
        }

        return calc_split_horizontal_custom(full_width, spacing, split_size);
    }
    
    
    /// <returns>X = position, Y = width</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector2[] calc_split_horizontal_custom(float full_width, float spacing, params float[] split_ratios) {
        Vector2[] result   = new Vector2[split_ratios.Length];
        float     x_offset = 0;
        for (int idx = 0; idx < split_ratios.Length; idx++) {
            float width = full_width * split_ratios[idx];
            
            Vector2 split = new () {
                x = x_offset,
                y = width,
            };

            x_offset += width;
            
            if (idx == 0) {
                split.y -= spacing * 0.5f;
            }
            else if (idx == split_ratios.Length - 1) {
                split.x += spacing * 0.5f;
                split.y -= spacing * 0.5f;
            }
            else {
                split.x += spacing * 0.5f;
                split.y -= spacing;
            }
            
            result[idx] = split;
        }
        
        return result;
    }


    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Rect[] divide_horizontal_fixed_from_left(this Rect rect, float spacing, float left_rect_size) {
        Rect[] result_rects = new Rect[2];
        result_rects[0]       = rect;
        result_rects[0].width = left_rect_size;
        
        result_rects[1]       =  rect;
        result_rects[1].x     =  result_rects[0].xMax + spacing;
        result_rects[1].width -= result_rects[0].width + spacing;
        
        return result_rects;
    }
    
        
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Rect[] divide_horizontal_fixed_from_right(this Rect rect, float spacing, float right_rect_size) {
        Rect[] result_rects = new Rect[2];
        result_rects[0]       =  rect;
        result_rects[0].width -= right_rect_size + spacing;
        
        result_rects[1]       =  rect;
        result_rects[1].width =  right_rect_size;
        result_rects[1].x     += result_rects[0].xMax + spacing;
        
        return result_rects;
    }
    
    
    
    
    
    
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Rect[] split_vertical_custom(this Rect rect, float spacing, params float[] split_ratios) {
        Rect[] result_rects = new Rect[split_ratios.Length];
        float y_offset = rect.y;
        for (int idx = 0; idx < split_ratios.Length; idx++) {
            float height = rect.height * split_ratios[idx];
            
            Rect split = new () {
                x = rect.x,
                width = rect.width,

                y = y_offset,
                height = height,
            };

            y_offset += height;
            
            if (idx == 0) {
                split = split.trim_bottom(spacing * 0.5f);
            }
            else if (idx == split_ratios.Length - 1) {
                split = split.trim_top(spacing * 0.5f);
            }
            else {
                split = split.trim_vertical(spacing);
            }
            
            result_rects[idx] = split;
        }
        
        return result_rects;
    }

    
    
    

#if UNITY_EDITOR

    const float DEBUG_COLOR_SCALE = 0.67f;
    // Debugging stuff
    public static void debug_display_colored_rects(ref int color_index, params Rect[] rects) {
        for (int idx = 0; idx < rects.Length; idx++) {
            float r = Mathf.Abs(Mathf.Sin(color_index++ * DEBUG_COLOR_SCALE));
            float g = Mathf.Abs(Mathf.Sin(color_index++ * DEBUG_COLOR_SCALE));
            float b = Mathf.Abs(Mathf.Sin(color_index++ * DEBUG_COLOR_SCALE));
            UnityEditor.EditorGUI.DrawRect(rects[idx], new Color(r,g,b));
        }
    }
    
    // Debugging stuff
    public static void debug_display_colored_rects(params Rect[] rects) {
        int   color_index = 0;
        for (int idx = 0; idx < rects.Length; idx++) {
            float r = Mathf.Abs(Mathf.Sin(color_index++ * DEBUG_COLOR_SCALE));
            float g = Mathf.Abs(Mathf.Sin(color_index++ * DEBUG_COLOR_SCALE));
            float b = Mathf.Abs(Mathf.Sin(color_index++ * DEBUG_COLOR_SCALE));
            UnityEditor.EditorGUI.DrawRect(rects[idx], new Color(r,g,b));
        }
    }
    
    public static int debug_display_colored_rects(this Rect[] rects, int color_index = 0) {
        for (int idx = 0; idx < rects.Length; idx++) {
            float r = Mathf.Abs(Mathf.Sin(color_index++ * DEBUG_COLOR_SCALE));
            float g = Mathf.Abs(Mathf.Sin(color_index++ * DEBUG_COLOR_SCALE));
            float b = Mathf.Abs(Mathf.Sin(color_index++ * DEBUG_COLOR_SCALE));
            UnityEditor.EditorGUI.DrawRect(rects[idx], new Color(r,g,b));
        }

        return color_index;
    }
    
    public static void debug_display_colored_rects(this Rect[] rects, ref int color_index) {
        for (int idx = 0; idx < rects.Length; idx++) {
            float r = Mathf.Abs(Mathf.Sin(color_index++ * DEBUG_COLOR_SCALE));
            float g = Mathf.Abs(Mathf.Sin(color_index++ * DEBUG_COLOR_SCALE));
            float b = Mathf.Abs(Mathf.Sin(color_index++ * DEBUG_COLOR_SCALE));
            UnityEditor.EditorGUI.DrawRect(rects[idx], new Color(r,g,b));
        }
    }
    
    public static int debug_display_colored_rects(this Rect rect, int color_index = 0) {
        float r = Mathf.Abs(Mathf.Sin(color_index++ * DEBUG_COLOR_SCALE));
        float g = Mathf.Abs(Mathf.Sin(color_index++ * DEBUG_COLOR_SCALE));
        float b = Mathf.Abs(Mathf.Sin(color_index++ * DEBUG_COLOR_SCALE));
        UnityEditor.EditorGUI.DrawRect(rect, new Color(r,g,b));
        return color_index;
    }
    
    public static void debug_display_colored_rects(this Rect rect, ref int color_index) {
        float r = Mathf.Abs(Mathf.Sin(color_index++ * DEBUG_COLOR_SCALE));
        float g = Mathf.Abs(Mathf.Sin(color_index++ * DEBUG_COLOR_SCALE));
        float b = Mathf.Abs(Mathf.Sin(color_index++ * DEBUG_COLOR_SCALE));
        UnityEditor.EditorGUI.DrawRect(rect, new Color(r,g,b));
    }
    
#endif
}