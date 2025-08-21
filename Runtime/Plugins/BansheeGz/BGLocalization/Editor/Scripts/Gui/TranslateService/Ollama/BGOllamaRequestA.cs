namespace Origine.BGDatabase.Editor
{
    public abstract class BGOllamaRequestA : BGHttpRequest
    {
        public  static JSONObject BaseRequest(bool addSeed = false)
        {
            var jsonRequest = new JSONObject();
            jsonRequest.Add("model", BGSettingsLocalization.Model.OllamaModel);
            jsonRequest.Add("stream", false);
            jsonRequest.Add("keep_alive", BGSettingsLocalization.Model.OllamaKeepAlive + "m");
            if (addSeed && BGSettingsLocalization.Model.OllamaSeed != 0)
            {
                var options = AddObject(jsonRequest,"options");
                options.Add("seed", BGSettingsLocalization.Model.OllamaSeed);
            }
            return jsonRequest;
        }

        public static JSONObject AddObject(JSONObject node, string name)
        {
            var jsonObject = new JSONObject();
            node.Add(name, jsonObject);
            return jsonObject;
        }
    }
}