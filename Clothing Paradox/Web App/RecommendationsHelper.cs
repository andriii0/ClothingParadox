using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Http;
using Newtonsoft.Json;

namespace Web_App
{
    public static class RecommendationsHelper
    {
        private const string ViewedProductTagsKey = "ViewedProductTags";
        private const string ViewedProductIdsKey = "ViewedProductIds";

        public static List<int> GetViewedProductTags(this ISession session)
        {
            var tagsJson = session.GetString(ViewedProductTagsKey);
            return string.IsNullOrEmpty(tagsJson)
                ? new List<int>()
                : JsonConvert.DeserializeObject<List<int>>(tagsJson);
        }

        public static void AddViewedProductTags(this ISession session, IEnumerable<int> tags)
        {
            var existingTags = session.GetViewedProductTags();
            existingTags.AddRange(tags);
            existingTags = existingTags.Distinct().Take(20).ToList();

            session.SetString(ViewedProductTagsKey, JsonConvert.SerializeObject(existingTags));
        }

        public static List<int> GetViewedProductIds(this ISession session)
        {
            var productsJson = session.GetString(ViewedProductIdsKey);
            return string.IsNullOrEmpty(productsJson)
                ? new List<int>()
                : JsonConvert.DeserializeObject<List<int>>(productsJson);
        }

        public static void AddViewedProductId(this ISession session, int productId)
        {
            var existingProductIds = session.GetViewedProductIds();
            if (!existingProductIds.Contains(productId))
            {
                existingProductIds.Add(productId);
                session.SetString(ViewedProductIdsKey, JsonConvert.SerializeObject(existingProductIds));
            }
        }
    }

}