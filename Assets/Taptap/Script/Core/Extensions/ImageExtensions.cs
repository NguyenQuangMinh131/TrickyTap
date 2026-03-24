using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public static class ImageExtensions {
		
		public static void SetSpriteFitSize(this Image image, Sprite sprite, float maxWidth, float maxHeight) {
			if (sprite == null) {
				Debug.LogError("sprite is null");
				return;
			}

			/*if (image.rectTransform.sizeDelta.x < maxWidth)
			{
				maxWidth = image.rectTransform.sizeDelta.x;
			}

			if (image.rectTransform.sizeDelta.y < maxHeight)
			{
				maxHeight = image.rectTransform.sizeDelta.y;
			}*/
			var spriteSize = sprite.rect.size;
			var width = spriteSize.x;
			var height = spriteSize.y;
			if(spriteSize.x >= spriteSize.y) { // follow width
				if(width > maxWidth) {
					var ratio = width / maxWidth;
					width = maxWidth;
					height /= ratio;
				} else {
					var ratio = maxWidth / width;
					width = maxWidth;
					height *= ratio;
				}
			} else { // follow height
				if(height > maxHeight) {
					var ratio = height / maxHeight;
					height = maxHeight;
					width /= ratio;
				} else {
					var ratio = maxHeight / height;
					height = maxHeight;
					width *= ratio;
				}
			}
			image.rectTransform.sizeDelta = new Vector2(width, height);
			image.sprite = sprite;
		}
		
		public static void SetSpriteNativeSize(this Image image, Sprite sprite, float maxWidth, float maxHeight) {
			if (sprite == null) {
				Debug.LogError("sprite is null");
				return;
			}
			var spriteSize = sprite.rect.size;
			var width = spriteSize.x;
			var height = spriteSize.y;
			if(spriteSize.x >= spriteSize.y) { // follow width
				if(width > maxWidth) {
					var ratio = width / maxWidth;
					width = maxWidth;
					height /= ratio;
				}
			} else { // follow height
				if(height > maxHeight) {
					var ratio = height / maxHeight;
					height = maxHeight;
					width /= ratio;
				}
			}
			image.rectTransform.sizeDelta = new Vector2(width, height);
			image.sprite = sprite;
		}
		
		/// <summary>
		/// Set Sprite with fitting to Sprite size
		/// </summary>
		/// <param name="image"></param>
		/// <param name="sprite"></param>
		public static void SetSpriteNativeSize(this Image image, Sprite sprite) {
			if (sprite == null) {
				Debug.LogError("sprite is null");
				return;
			}
			image.sprite = sprite;
			image.SetNativeSize();
		} 
		
		/// <summary>
		/// Set Sprite with fitting to Image (origin size from transform) size
		/// </summary>
		/// <param name="image"></param>
		/// <param name="sprite"></param>
		public static void SetImageNativeSize(this Image image, Sprite sprite) {
			if (sprite == null) {
				Debug.LogError("sprite is null");
				return;
			}
			var originSize = image.rectTransform.rect.size;
			// var spriteSize = new Vector2(sprite.texture.width, sprite.texture.height);
			var spriteRatio = sprite.texture.width / sprite.texture.height;

			if (originSize.x >= originSize.y) { // Landscape view => base on width
				var newHeight = originSize.x / spriteRatio;
				image.rectTransform.sizeDelta = new Vector2(originSize.x, newHeight);
			} else {  // Portrait view => base on height
				var newWidth = originSize.x * spriteRatio;
				image.rectTransform.sizeDelta = new Vector2(newWidth, originSize.y);
			}

			image.sprite = sprite;
		}
	}