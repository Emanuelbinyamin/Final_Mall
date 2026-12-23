
# CSS Variables Guide

## What is `:root`?
`:root` is a CSS pseudo-class that targets the document's root element (the `<html>` element in HTML documents). It has a higher specificity than the `html` selector (1.0 vs 0.0).

### Why use `:root`?
- Variables declared inside `:root` become **global** and can be used throughout your entire stylesheet.
- Using `:root` instead of `html` makes your variables harder to accidentally override.
- Think of `:root` as the **control panel** for your webpage's global settings.

### Pseudo-Class Reminder
A **pseudo-class** is a special selector in CSS that applies styles based on certain conditions, even if you didn’t explicitly add a class in HTML. Examples:
- `:root` → The hidden root element.
- `:hover` → Styles applied when the mouse hovers over an element.

---

## CSS Variables Explained
CSS variables (also known as **custom properties**) are defined using the `--` prefix and can be reused throughout your CSS.

### Example CSS Variables:
```css
:root {
  --primary-color: #2c3e50;       /* Main brand color (dark blue) */
  --secondary-color: #3498db;     /* Secondary color (bright blue) */
  --accent-color: #e74c3c;        /* Accent color for emphasis (red) */
  --success-color: #2ecc71;       /* Success state color (green) */
  --text-color: #333;             /* Primary text color (dark gray) */
  --shadow: 0 4px 6px rgba(0, 0, 0, 0.1); /* Default shadow effect */
}
```

Now, you can use these variables anywhere in your CSS:
```css
button {
  background-color: var(--primary-color);
  color: var(--text-color);
  box-shadow: var(--shadow);
}
```

This makes your styles more **consistent, scalable, and easier to maintain**.

---

## Global Styles

```css
body {
    /* Font Choice */
    font-family: 'Poppins', sans-serif; /* Uses Poppins font (needs to be loaded) */
    
    /* Background Setup */
    background-image: url('../images/fronthomes/fronthome2.jpg'); /* Wallpaper image */
    background-size: cover; /* Stretches image to fill screen */
    background-position: center; /* Centers the image */
    background-repeat: no-repeat; /* Prevents tiling */
    background-attachment: fixed; /* Keeps the background static when scrolling */
    
    /* Box Model */
    box-sizing: border-box; /* Ensures padding/border are included in width calculations */
    /* Example:
       Without it: width: 300px + padding: 20px = 340px total
       With it: width: 300px includes padding = always 300px */
}

```

---

## Layout Classes Explained

### `.grid` Class

- **Display:**  
  Uses CSS Grid with `display: grid`.

- **Responsive Columns:**  
  ```css
  grid-template-columns: repeat(auto-fit, minmax(250px, 1fr));
  ```  
  This creates as many columns as will fit, where each column is at least 250px wide and expands (using a fraction unit) to fill available space.

- **Gap:**  
  ```css
  gap: 30px;
  ```  
  Adds 30px of space between grid items.

- **Vertical Stacking (Override):**  
  ```css
  grid-template-columns: 1fr;
  ```  
  This rule forces the grid to use a single column, stacking items vertically. It can serve as an override for specific scenarios.

---

### `.royal-grid` Class

- **Display:**  
  Uses CSS Grid with `display: grid`.

- **Two-Column Layout:**  
  ```css
  grid-template-columns: repeat(2, 1fr);
  ```  
  Splits the container into two equal columns.

- **Spacing & Margin:**  
  ```css
  gap: 1rem;
  margin-top: 8%;
  ```  
  Adds a 1rem gap between grid items and an 8% margin at the top.

#### `.royal-grid .royal-switch-mode`

- **Full-Width Element:**  
  ```css
  grid-column: 1 / -1;
  ```  
  This makes the element span from the first to the last column, effectively taking up the full grid width.

---

### `.client-row` Class

- **Display:**  
  Uses Flexbox with `display: flex`.

- **Spacing & Wrapping:**  
  ```css
  gap: 1rem;
  flex-wrap: wrap;
  ```  
  Creates a 1rem gap between items and allows them to wrap onto new lines if needed.

- **Equal Flex Items:**  
  ```css
  .client-row > * {
      flex: 1;
  }
  ```  
  Ensures that all direct child elements share equal space within the flex container.

---

Here's a concise, stylish explanation for each property in your Flexbox container:

---

## Flexbox Container Explained

```css
.flex-container {
    display: flex;              /* Activates Flexbox layout for the container */
    flex-direction: column;     /* Stacks children vertically (top-to-bottom) */
    flex-wrap: wrap;            /* Allows items to wrap onto a new column if needed */
    align-items: center;        /* Centers items along the cross-axis (horizontally in this case) */
    justify-content: center;    /* Centers items along the main axis (vertically) */
    gap: 6px;                   /* Adds 6px of spacing between items */
}
```

- **display: flex;**  
  Turns the container into a flex context so that its child elements become flexible items.

- **flex-direction: column;**  
  Arranges the flex items in a vertical column rather than the default horizontal row.

- **flex-wrap: wrap;**  
  Allows items to wrap onto new "lines" (or columns, in this vertical setup) if there isn't enough space.

- **align-items: center;**  
  Centers the items along the cross-axis (horizontal centering for a column layout).

- **justify-content: center;**  
  Centers the items along the main axis (vertical centering in a column layout).

- **gap: 6px;**  
  Provides a 6px gap between each flex item, ensuring consistent spacing.

---

## Transforms

CSS transforms allow elements to be moved, scaled, rotated, and skewed without affecting surrounding elements. Below are some commonly used transformations:

### Translation

```css
transform: translateY(-1px);
```
Moves the element **1 pixel up** along the Y-axis, often used for subtle hover effects or fine positioning adjustments.

```css
transform: translateX(-50%);
```
Shifts the element **leftward by 50% of its own width**, useful for centering elements horizontally when combined with `left: 50%`.

```css
transform: translate(-50%, -50%);
```
Moves the element **both left and up by 50% of its own dimensions**, commonly used for **absolute centering** within a parent container.

```css
transform: translateZ(10px);
```
Pushes the element **10 pixels forward along the Z-axis**, giving a slight 3D depth effect when combined with `perspective`.

### 3D Transformations

```css
transform-style: preserve-3d;
```
Ensures that child elements retain their 3D positioning instead of flattening into the parent’s plane.

```css
perspective: 1000px;
```
Creates a **depth effect** by setting a perspective distance, making elements appear closer or farther in a 3D space.

These transformations enhance animations, UI elements, and layouts by enabling dynamic positioning and depth effects.

---

## Transitions

CSS transitions allow smooth animations between different states, enhancing the user experience by making interactions feel more natural.

### Background & Transform Transition

```css
transition: background-color 0.3s ease, transform 0.2s ease;
```
Creates a **smooth transition** when changing the background color or applying a transform. The `ease` timing function provides a gradual acceleration and deceleration.

### Global Transition

```css
transition: all 0.3s ease-in-out;
```
Applies a **smooth transition** to all properties over `0.3s`, starting slowly (`ease-in`), speeding up, and then slowing down again (`ease-out`).

### Slow Transition

```css
transition: all 0.5s ease;
```
A slightly **slower transition** for a smoother effect, applied to all properties.

### Custom Timing Function

```css
transition: all 0.4s cubic-bezier(0.25, 0.46, 0.45, 0.94);
```
Uses a **custom cubic-bezier curve** for a more dynamic motion effect. This curve provides a **snappy** yet smooth transition.

Transitions help create fluid interactions, making UI elements feel more responsive and engaging.

---

## Animations

CSS animations enable elements to change their styles over time, creating engaging visual effects. Below are different types of animations and their behaviors.

### Appearing Animation

```css
animation: tag-appear 0.3s ease-out;
```
- **Effect**: Gradually reveals the element.  
- **Timing Function**: `ease-out` makes the animation start fast and slow down towards the end, creating a smooth entrance.

### Pulsing Animation

```css
animation: pulse 1.5s infinite ease-in-out;
```
- **Effect**: The element smoothly grows and shrinks, creating a breathing effect.  
- **Timing Function**: `ease-in-out` makes the animation accelerate at the start and slow down at the end.  
- **Looping**: The `infinite` keyword makes it repeat continuously.

### Glowing Title Animation

```css
animation: glowTitle 3s forwards infinite;
```
- **Effect**: Applies a glowing effect to a title.  
- **Timing Function**: The animation follows a defined keyframe pattern.  
- **Persistence**: The `forwards` keyword ensures the final state remains after completion.  
- **Looping**: The `infinite` keyword makes it repeat endlessly.

### Additional Timing Functions:
- **`ease`**: Starts slow, speeds up, then slows down.  
- **`ease-in`**: Starts slow and speeds up.  
- **`ease-out`**: Starts fast and slows down.  
- **`linear`**: Moves at a constant speed.  
- **`cubic-bezier(x, y, z, w)`**: Custom-defined speed curve for precise control.

Using these animations, you can create dynamic, engaging UI elements that enhance user experience.

---

## Text Styles

Enhance your typography and readability with these carefully crafted text styles:

### Basic Text Formatting

```css
.italic {
    font-style: italic;
}

.bold {
    font-weight: 800;
}
```
- **Italic:** Slants the text for emphasis.
- **Bold:** Applies a heavy font weight for stronger emphasis.

### Spacing & Wrapping

```css
.line-height {
    line-height: 1.6;
}

.word-wrap {
    word-wrap: break-word;
}

.white-space-normal {
    white-space: normal;
}

.white-space-pre {
    white-space: pre-wrap; /* Preserves line breaks and wraps text */
}
```
- **Line Height:** Increases space between lines for better readability.
- **Word Wrap:** Ensures long words break and wrap to avoid overflow.
- **White Space Normal:** Standardizes spacing between words.
- **White Space Pre:** Maintains line breaks while still wrapping text.

### Visual Enhancements

```css
.text-shadow {
    text-shadow: 1px 1px 2px rgba(0, 0, 0, 0.1);
}

.letter-spacing {
    letter-spacing: 3px;
}
```
- **Text Shadow:** Adds a subtle shadow to text, giving it depth.
- **Letter Spacing:** Increases spacing between characters for a refined look.

### Responsive Font Sizes

```css
.font-size-small {
    font-size: 0.9rem;
}

.font-size-clamped {
    font-size: clamp(0.3rem, 0.45vw, 0.45rem);
}
```
- **Small Font Size:** Sets a slightly smaller text size.
- **Clamped Font Size:** Uses `clamp()` to adapt font size between a minimum, preferred, and maximum value based on the viewport.

These styles can be combined and customized to create visually appealing and responsive text elements.

---

## Visual Effects

CSS visual effects enhance user interfaces by applying advanced filters and shadows to create depth, focus, and a modern aesthetic. Below is a detailed explanation of each effect:

### Blur Background

```css
.blur-bg {
    backdrop-filter: blur(5px); /* Apply blur effect */
}
```
- **Effect**: Applies a 5px blur to the backdrop, ideal for creating a frosted glass look that softens background elements while keeping the foreground crisp.

### Enhanced Visuals

```css
.enhanced {
    filter: saturate(1.2) contrast(1.1);
}
```
- **Effect**: Boosts visual appeal by increasing saturation by 20% and contrast by 10%, making colors more vibrant and details more pronounced.

### Left Shadow

```css
.shadow-left {
    box-shadow: -2px 0 8px rgba(0, 0, 0, 0.2); /* Shadow on the left edge */
}
```
- **Effect**: Casts a subtle shadow on the left side of the element, adding depth and separation from the background.

### Glowing Shadow

```css
.glow-shadow {
    box-shadow: 0 0 30px rgba(255, 215, 0, 0.5), inset 0 0 15px #32e21e !important;
}
```
- **Effect**: Combines an outer glow (a soft, radiant halo) with an inner inset glow, creating a dynamic effect that emphasizes the element. The `!important` ensures the style takes precedence.

### Color-Based Shadow

```css
.color-shadow {
    box-shadow: 0 0 10px currentColor;
}
```
- **Effect**: Generates a shadow using the element's current color, ensuring consistency with your design's palette while adding a subtle, stylish glow.

---



## Layout and Positioning

### Full Viewport Height & Scrollable Content

```css
height: 100vh;
```
Ensures the element takes up the full height of the viewport, making it responsive to different screen sizes. This is useful for creating sections that always fit within the screen.

```css
overflow-y: auto;
```
Allows vertical scrolling only when the content exceeds the container’s height. This prevents unnecessary scrollbars while ensuring accessibility for longer content.


---

## CSS Reset Utilities  
**`all: unset`** - Removes default browser styles (margins, padding, fonts)  
**`outline: none`** - Disables focus outline rings (⚠️ use `:focus-visible` for accessible alternatives)  


---

# CSS `object-fit` Property: `.object-cover` & `.object-contain`

Control how media content resizes within containers using these CSS utility classes.

## Key Comparison

| Feature          | `.object-cover`                    | `.object-contain`                   |
|------------------|------------------------------------|--------------------------------------|
| **Aspect Ratio** | Preserved                          | Preserved                            |
| **Cropping**     | Possible                           | None                                 |
| **Empty Space**  | None                               | Possible                             |
| **Use Case**     | Fill container completely          | Show full media without cropping    |

## Class Details

### .object-cover
- Fills entire container
- Maintains aspect ratio
- May crop media
- Ideal for hero images/cover photos

### .object-contain
- Fits media within container
- Maintains aspect ratio
- May show empty space
- Best for product images/unedited content

---

In CSS, `::before` and `::after` are pseudo-elements that allow you to insert content before or after an element's actual content without modifying the HTML structure. This is particularly useful for adding decorative elements or supplementary information purely through CSS.

**Usage:**

- **`::before`**: Inserts content immediately before the selected element's content.
- **`::after`**: Inserts content immediately after the selected element's content.

**Example:**

To add a decorative "X" icon after elements with the class `.hide-button`:


```css
.hide-button::after {
    content: "✕"; /* X icon */
}
```

This CSS rule will display an "✕" symbol immediately following the content of any element with the class `hide-button`.

**Note:**

- The `content` property is mandatory for these pseudo-elements; without it, they will not render.
- While `::before` and `::after` are powerful for adding non-essential content or styling, they should not be used for inserting critical information, as the content they generate may not be accessible to all users, particularly those using screen readers.

---

## Optimized Elements

The `will-change` property acts as a performance hint to the browser, preparing it for upcoming changes. It’s ideal for elements that will soon experience modifications like animations, transitions, or dynamic UI updates. By declaring expected changes in advance, the browser can optimize rendering for smoother performance.

### Example Classes

```css
/* Prepares for upcoming transform changes */
.optimized-transform {
    will-change: transform;
}

/* Prepares for changes in transform, width, and height */
.optimized-size {
    will-change: transform, width, height;
}
```

> **Note:** Use `will-change` sparingly. Overuse can lead to unnecessary resource allocation, so apply it only where performance gains are essential.

---


## Notes

```css
   em: Relative to the current element's font-size (e.g., if 16px, 1em = 16px).
   rem: Relative to the root element's font-size (usually <html>; if 16px, 1rem = 16px).
   vh: 1% of the viewport's height.
   vw: 1% of the viewport's width; vmin/vmax use the smaller/larger of height or width.

```
---

