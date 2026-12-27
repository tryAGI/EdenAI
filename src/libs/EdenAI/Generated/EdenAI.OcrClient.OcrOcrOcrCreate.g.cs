
#nullable enable

namespace EdenAI
{
    public partial class OcrClient
    {


        private static readonly global::EdenAI.EndPointSecurityRequirement s_OcrOcrOcrCreateSecurityRequirement0 =
            new global::EdenAI.EndPointSecurityRequirement
            {
                Authorizations = new global::EdenAI.EndPointAuthorizationRequirement[]
                {                    new global::EdenAI.EndPointAuthorizationRequirement
                    {
                        Type = "Http",
                        SchemeId = "FeatureApiAuth",
                        Location = "Header",
                        Name = "Bearer",
                        FriendlyName = "Bearer",
                    },
                },
            };
        private static readonly global::EdenAI.EndPointSecurityRequirement[] s_OcrOcrOcrCreateSecurityRequirements =
            new global::EdenAI.EndPointSecurityRequirement[]
            {                s_OcrOcrOcrCreateSecurityRequirement0,
            };
        partial void PrepareOcrOcrOcrCreateArguments(
            global::System.Net.Http.HttpClient httpClient,
            global::EdenAI.OcrocrOcrRequest request);
        partial void PrepareOcrOcrOcrCreateRequest(
            global::System.Net.Http.HttpClient httpClient,
            global::System.Net.Http.HttpRequestMessage httpRequestMessage,
            global::EdenAI.OcrocrOcrRequest request);
        partial void ProcessOcrOcrOcrCreateResponse(
            global::System.Net.Http.HttpClient httpClient,
            global::System.Net.Http.HttpResponseMessage httpResponseMessage);

        partial void ProcessOcrOcrOcrCreateResponseContent(
            global::System.Net.Http.HttpClient httpClient,
            global::System.Net.Http.HttpResponseMessage httpResponseMessage,
            ref string content);

        /// <summary>
        /// OCR<br/>
        /// &lt;details&gt;&lt;summary&gt;&lt;strong style='color: #0072a3; cursor: pointer'&gt;Available Providers&lt;/strong&gt;&lt;/summary&gt;<br/>
        /// |Provider|Model|Version|Price|Billing unit|<br/>
        /// |----|----|-------|-----|------------|<br/>
        /// |**amazon**|-|`boto3 (v1.15.18)`|1.5 (per 1000 page)|1 page<br/>
        /// |**google**|-|`v1`|1.5 (per 1000 page)|1 page<br/>
        /// |**microsoft**|-|`v3.2`|1.0 (per 1000 page)|1 page<br/>
        /// |**sentisight**|-|`v3.3.1`|0.75 (per 1000 file)|1 file<br/>
        /// |**api4ai**|-|`v1.0.0`|3.0 (per 1000 request)|1 request<br/>
        /// |**mistral**|-|`v1`|4.4 (per 1000 page)|1 page<br/>
        /// |**mistral**|**mistral-ocr-2512**|`v1`|2.2 (per 1000 page)|None page<br/>
        /// |**mistral**|**mistral-ocr-3**|`v1`|2.2 (per 1000 page)|None page<br/>
        /// |**mistral**|**mistral-ocr-3-0**|`v1`|2.2 (per 1000 page)|None page<br/>
        /// |**mistral**|**mistral-ocr-4**|`v1`|4.4 (per 1000 page)|None page<br/>
        /// |**mistral**|**mistral-ocr-4-0**|`v1`|4.4 (per 1000 page)|None page<br/>
        /// |**mistral**|**mistral-ocr-4-1**|`v1`|4.4 (per 1000 page)|None page<br/>
        /// |**mistral**|**mistral-ocr-latest**|`v1`|4.4 (per 1000 page)|None page<br/>
        /// |**ionos**|-|`v1`|0.33 (per 1000000 token)|None token<br/>
        /// |**ionos**|**lightonai/LightOnOCR-2-1B**|`v1`|0.33 (per 1000000 token)|None token<br/>
        /// &lt;/details&gt;<br/>
        /// &lt;details&gt;&lt;summary&gt;Supported Languages&lt;/summary&gt;<br/>
        /// |Name|Value|<br/>
        /// |----|-----|<br/>
        /// |**Abaza**|`abq`|<br/>
        /// |**Adyghe**|`ady`|<br/>
        /// |**Afrikaans**|`af`|<br/>
        /// |**Albanian**|`sq`|<br/>
        /// |**Angika**|`anp`|<br/>
        /// |**Arabic**|`ar`|<br/>
        /// |**Assamese**|`as`|<br/>
        /// |**Asturian**|`ast`|<br/>
        /// |**Avaric**|`av`|<br/>
        /// |**Awadhi**|`awa`|<br/>
        /// |**Azerbaijani**|`az`|<br/>
        /// |**Bagheli**|`bfy`|<br/>
        /// |**Basque**|`eu`|<br/>
        /// |**Belarusian**|`be`|<br/>
        /// |**Bengali**|`bn`|<br/>
        /// |**Bhojpuri**|`bho`|<br/>
        /// |**Bihari languages**|`bh`|<br/>
        /// |**Bislama**|`bi`|<br/>
        /// |**Bodo (India)**|`brx`|<br/>
        /// |**Bosnian**|`bs`|<br/>
        /// |**Braj**|`bra`|<br/>
        /// |**Breton**|`br`|<br/>
        /// |**Bulgarian**|`bg`|<br/>
        /// |**Bundeli**|`bns`|<br/>
        /// |**Buriat**|`bua`|<br/>
        /// |**Camling**|`rab`|<br/>
        /// |**Catalan**|`ca`|<br/>
        /// |**Cebuano**|`ceb`|<br/>
        /// |**Chamorro**|`ch`|<br/>
        /// |**Chechen**|`ce`|<br/>
        /// |**Chhattisgarhi**|`hne`|<br/>
        /// |**Chinese**|`zh`|<br/>
        /// |**Cornish**|`kw`|<br/>
        /// |**Corsican**|`co`|<br/>
        /// |**Crimean Tatar**|`crh`|<br/>
        /// |**Croatian**|`hr`|<br/>
        /// |**Czech**|`cs`|<br/>
        /// |**Danish**|`da`|<br/>
        /// |**Dargwa**|`dar`|<br/>
        /// |**Dari**|`prs`|<br/>
        /// |**Dhimal**|`dhi`|<br/>
        /// |**Dogri (macrolanguage)**|`doi`|<br/>
        /// |**Dutch**|`nl`|<br/>
        /// |**English**|`en`|<br/>
        /// |**Erzya**|`myv`|<br/>
        /// |**Estonian**|`et`|<br/>
        /// |**Faroese**|`fo`|<br/>
        /// |**Fijian**|`fj`|<br/>
        /// |**Filipino**|`fil`|<br/>
        /// |**Finnish**|`fi`|<br/>
        /// |**French**|`fr`|<br/>
        /// |**Friulian**|`fur`|<br/>
        /// |**Gagauz**|`gag`|<br/>
        /// |**Galician**|`gl`|<br/>
        /// |**German**|`de`|<br/>
        /// |**Gilbertese**|`gil`|<br/>
        /// |**Goan Konkani**|`gom`|<br/>
        /// |**Gondi**|`gon`|<br/>
        /// |**Gurung**|`gvr`|<br/>
        /// |**Haitian**|`ht`|<br/>
        /// |**Halbi**|`hlb`|<br/>
        /// |**Hani**|`hni`|<br/>
        /// |**Haryanvi**|`bgc`|<br/>
        /// |**Hawaiian**|`haw`|<br/>
        /// |**Hindi**|`hi`|<br/>
        /// |**Hmong Daw**|`mww`|<br/>
        /// |**Ho**|`hoc`|<br/>
        /// |**Hungarian**|`hu`|<br/>
        /// |**Icelandic**|`is`|<br/>
        /// |**Inari Sami**|`smn`|<br/>
        /// |**Indonesian**|`id`|<br/>
        /// |**Ingush**|`inh`|<br/>
        /// |**Interlingua (International Auxiliary Language Association)**|`ia`|<br/>
        /// |**Inuktitut**|`iu`|<br/>
        /// |**Irish**|`ga`|<br/>
        /// |**Italian**|`it`|<br/>
        /// |**Japanese**|`ja`|<br/>
        /// |**Jaunsari**|`jns`|<br/>
        /// |**Javanese**|`jv`|<br/>
        /// |**K'iche'**|`quc`|<br/>
        /// |**Kabardian**|`kbd`|<br/>
        /// |**Kabuverdianu**|`kea`|<br/>
        /// |**Kachin**|`kac`|<br/>
        /// |**Kalaallisut**|`kl`|<br/>
        /// |**Kangri**|`xnr`|<br/>
        /// |**Kara-Kalpak**|`kaa`|<br/>
        /// |**Karachay-Balkar**|`krc`|<br/>
        /// |**Kashubian**|`csb`|<br/>
        /// |**Kazakh**|`kk`|<br/>
        /// |**Khaling**|`klr`|<br/>
        /// |**Khasi**|`kha`|<br/>
        /// |**Kirghiz**|`ky`|<br/>
        /// |**Korean**|`ko`|<br/>
        /// |**Korku**|`kfq`|<br/>
        /// |**Koryak**|`kpy`|<br/>
        /// |**Kosraean**|`kos`|<br/>
        /// |**Kumarbhag Paharia**|`kmj`|<br/>
        /// |**Kumyk**|`kum`|<br/>
        /// |**Kurdish**|`ku`|<br/>
        /// |**Kurukh**|`kru`|<br/>
        /// |**Kölsch**|`ksh`|<br/>
        /// |**Lak**|`lbe`|<br/>
        /// |**Lakota**|`lkt`|<br/>
        /// |**Latin**|`la`|<br/>
        /// |**Latvian**|`lv`|<br/>
        /// |**Lezghian**|`lez`|<br/>
        /// |**Lithuanian**|`lt`|<br/>
        /// |**Lower Sorbian**|`dsb`|<br/>
        /// |**Lule Sami**|`smj`|<br/>
        /// |**Luxembourgish**|`lb`|<br/>
        /// |**Mahasu Pahari**|`bfz`|<br/>
        /// |**Maithili**|`mai`|<br/>
        /// |**Malay (macrolanguage)**|`ms`|<br/>
        /// |**Maltese**|`mt`|<br/>
        /// |**Manx**|`gv`|<br/>
        /// |**Maori**|`mi`|<br/>
        /// |**Marathi**|`mr`|<br/>
        /// |**Marshallese**|`mh`|<br/>
        /// |**Mongolian**|`mn`|<br/>
        /// |**Montenegrin**|`cnr`|<br/>
        /// |**Neapolitan**|`nap`|<br/>
        /// |**Nepali (macrolanguage)**|`ne`|<br/>
        /// |**Newari**|`new`|<br/>
        /// |**Niuean**|`niu`|<br/>
        /// |**Nogai**|`nog`|<br/>
        /// |**Northern Sami**|`se`|<br/>
        /// |**Norwegian**|`no`|<br/>
        /// |**Occitan (post 1500)**|`oc`|<br/>
        /// |**Old English (ca. 450-1100)**|`ang`|<br/>
        /// |**Ossetian**|`os`|<br/>
        /// |**Pali**|`pi`|<br/>
        /// |**Panjabi**|`pa`|<br/>
        /// |**Persian**|`fa`|<br/>
        /// |**Polish**|`pl`|<br/>
        /// |**Portuguese**|`pt`|<br/>
        /// |**Pushto**|`ps`|<br/>
        /// |**Romanian**|`ro`|<br/>
        /// |**Romansh**|`rm`|<br/>
        /// |**Russian**|`ru`|<br/>
        /// |**Sadri**|`sck`|<br/>
        /// |**Samoan**|`sm`|<br/>
        /// |**Sanskrit**|`sa`|<br/>
        /// |**Santali**|`sat`|<br/>
        /// |**Scots**|`sco`|<br/>
        /// |**Scottish Gaelic**|`gd`|<br/>
        /// |**Serbian**|`sr`|<br/>
        /// |**Sherpa**|`xsr`|<br/>
        /// |**Sirmauri**|`srx`|<br/>
        /// |**Skolt Sami**|`sms`|<br/>
        /// |**Slovak**|`sk`|<br/>
        /// |**Slovenian**|`sl`|<br/>
        /// |**Somali**|`so`|<br/>
        /// |**Southern Sami**|`sma`|<br/>
        /// |**Spanish**|`es`|<br/>
        /// |**Swahili (macrolanguage)**|`sw`|<br/>
        /// |**Swedish**|`sv`|<br/>
        /// |**Tabassaran**|`tab`|<br/>
        /// |**Tagalog**|`tl`|<br/>
        /// |**Tajik**|`tg`|<br/>
        /// |**Tatar**|`tt`|<br/>
        /// |**Tetum**|`tet`|<br/>
        /// |**Thangmi**|`thf`|<br/>
        /// |**Tonga (Tonga Islands)**|`to`|<br/>
        /// |**Turkish**|`tr`|<br/>
        /// |**Turkmen**|`tk`|<br/>
        /// |**Tuvinian**|`tyv`|<br/>
        /// |**Uighur**|`ug`|<br/>
        /// |**Ukrainian**|`uk`|<br/>
        /// |**Upper Sorbian**|`hsb`|<br/>
        /// |**Urdu**|`ur`|<br/>
        /// |**Uzbek**|`uz`|<br/>
        /// |**Vietnamese**|`vi`|<br/>
        /// |**Volapük**|`vo`|<br/>
        /// |**Walser**|`wae`|<br/>
        /// |**Welsh**|`cy`|<br/>
        /// |**Western Frisian**|`fy`|<br/>
        /// |**Yucateco**|`yua`|<br/>
        /// |**Zhuang**|`za`|<br/>
        /// |**Zulu**|`zu`|<br/>
        /// &lt;/details&gt;&lt;details&gt;&lt;summary&gt;Supported Detailed Languages&lt;/summary&gt;<br/>
        /// |Name|Value|<br/>
        /// |----|-----|<br/>
        /// |**Auto detection**|`auto-detect`|<br/>
        /// |**Arabic (Pseudo-Accents)**|`ar-XA`|<br/>
        /// |**Belarusian**|`be-cyrl`|<br/>
        /// |**Belarusian (Latin)**|`be-latn`|<br/>
        /// |**Chinese (China)**|`zh-CN`|<br/>
        /// |**Chinese (Simplified)**|`zh-Hans`|<br/>
        /// |**Chinese (Taiwan)**|`zh-TW`|<br/>
        /// |**Chinese (Traditional)**|`zh-Hant`|<br/>
        /// |**Danish (Denmark)**|`da-DK`|<br/>
        /// |**Dutch (Netherlands)**|`nl-NL`|<br/>
        /// |**English (United States)**|`en-US`|<br/>
        /// |**Finnish (Finland)**|`fi-FI`|<br/>
        /// |**French (France)**|`fr-FR`|<br/>
        /// |**German (Germany)**|`de-DE`|<br/>
        /// |**Hungarian (Hungary)**|`hu-HU`|<br/>
        /// |**Italian (Italy)**|`it-IT`|<br/>
        /// |**Japanese (Japan)**|`ja-JP`|<br/>
        /// |**Kara-Kalpak (Cyrillic)**|`kaa-Cyrl`|<br/>
        /// |**Kazakh**|`kk-cyrl`|<br/>
        /// |**Kazakh (Latin)**|`kk-latn`|<br/>
        /// |**Korean (South Korea)**|`ko-KR`|<br/>
        /// |**Kurdish (Arabic)**|`ku-arab`|<br/>
        /// |**Kurdish (Latin)**|`ku-latn`|<br/>
        /// |**Polish**|`pl-PO`|<br/>
        /// |**Portuguese (Portugal)**|`pt-PT`|<br/>
        /// |**Region: Czechia**|`cz-CZ`|<br/>
        /// |**Region: Greece**|`gr-GR`|<br/>
        /// |**Russian (Russia)**|`ru-RU`|<br/>
        /// |**Serbian (Cyrillic, Montenegro)**|`sr-Cyrl-ME`|<br/>
        /// |**Serbian (Latin)**|`sr-latn`|<br/>
        /// |**Serbian (Latin, Montenegro)**|`sr-Latn-ME`|<br/>
        /// |**Spanish (Spain)**|`es-ES`|<br/>
        /// |**Swedish (Sweden)**|`sv-SE`|<br/>
        /// |**Turkish (Türkiye)**|`tr-TR`|<br/>
        /// |**Uzbek (Arabic)**|`uz-arab`|<br/>
        /// |**Uzbek (Cyrillic)**|`uz-cyrl`|<br/>
        /// &lt;/details&gt;&lt;a href='https://old-app.edenai.run/v2/models?technology=ocr-ocr' target='_blank' rel='noopener noreferrer' &gt;&lt;h4&gt;Supported Models&lt;/h4&gt;&lt;/a&gt;<br/>
        /// &lt;details&gt;&lt;summary&gt;Default Models&lt;/summary&gt;<br/>
        /// |Name|Value|<br/>
        /// |----|-----|<br/>
        /// |**ionos**|`lightonai/LightOnOCR-2-1B`|<br/>
        /// &lt;/details&gt;
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::EdenAI.ApiException"></exception>
        public async global::System.Threading.Tasks.Task<global::EdenAI.OcrocrResponseModel> OcrOcrOcrCreateAsync(

            global::EdenAI.OcrocrOcrRequest request,
            global::EdenAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default)
        {
            var __response = await OcrOcrOcrCreateAsResponseAsync(

                request: request,
                requestOptions: requestOptions,
                cancellationToken: cancellationToken
            ).ConfigureAwait(false);

            return __response.Body;
        }
        /// <summary>
        /// OCR<br/>
        /// &lt;details&gt;&lt;summary&gt;&lt;strong style='color: #0072a3; cursor: pointer'&gt;Available Providers&lt;/strong&gt;&lt;/summary&gt;<br/>
        /// |Provider|Model|Version|Price|Billing unit|<br/>
        /// |----|----|-------|-----|------------|<br/>
        /// |**amazon**|-|`boto3 (v1.15.18)`|1.5 (per 1000 page)|1 page<br/>
        /// |**google**|-|`v1`|1.5 (per 1000 page)|1 page<br/>
        /// |**microsoft**|-|`v3.2`|1.0 (per 1000 page)|1 page<br/>
        /// |**sentisight**|-|`v3.3.1`|0.75 (per 1000 file)|1 file<br/>
        /// |**api4ai**|-|`v1.0.0`|3.0 (per 1000 request)|1 request<br/>
        /// |**mistral**|-|`v1`|4.4 (per 1000 page)|1 page<br/>
        /// |**mistral**|**mistral-ocr-2512**|`v1`|2.2 (per 1000 page)|None page<br/>
        /// |**mistral**|**mistral-ocr-3**|`v1`|2.2 (per 1000 page)|None page<br/>
        /// |**mistral**|**mistral-ocr-3-0**|`v1`|2.2 (per 1000 page)|None page<br/>
        /// |**mistral**|**mistral-ocr-4**|`v1`|4.4 (per 1000 page)|None page<br/>
        /// |**mistral**|**mistral-ocr-4-0**|`v1`|4.4 (per 1000 page)|None page<br/>
        /// |**mistral**|**mistral-ocr-4-1**|`v1`|4.4 (per 1000 page)|None page<br/>
        /// |**mistral**|**mistral-ocr-latest**|`v1`|4.4 (per 1000 page)|None page<br/>
        /// |**ionos**|-|`v1`|0.33 (per 1000000 token)|None token<br/>
        /// |**ionos**|**lightonai/LightOnOCR-2-1B**|`v1`|0.33 (per 1000000 token)|None token<br/>
        /// &lt;/details&gt;<br/>
        /// &lt;details&gt;&lt;summary&gt;Supported Languages&lt;/summary&gt;<br/>
        /// |Name|Value|<br/>
        /// |----|-----|<br/>
        /// |**Abaza**|`abq`|<br/>
        /// |**Adyghe**|`ady`|<br/>
        /// |**Afrikaans**|`af`|<br/>
        /// |**Albanian**|`sq`|<br/>
        /// |**Angika**|`anp`|<br/>
        /// |**Arabic**|`ar`|<br/>
        /// |**Assamese**|`as`|<br/>
        /// |**Asturian**|`ast`|<br/>
        /// |**Avaric**|`av`|<br/>
        /// |**Awadhi**|`awa`|<br/>
        /// |**Azerbaijani**|`az`|<br/>
        /// |**Bagheli**|`bfy`|<br/>
        /// |**Basque**|`eu`|<br/>
        /// |**Belarusian**|`be`|<br/>
        /// |**Bengali**|`bn`|<br/>
        /// |**Bhojpuri**|`bho`|<br/>
        /// |**Bihari languages**|`bh`|<br/>
        /// |**Bislama**|`bi`|<br/>
        /// |**Bodo (India)**|`brx`|<br/>
        /// |**Bosnian**|`bs`|<br/>
        /// |**Braj**|`bra`|<br/>
        /// |**Breton**|`br`|<br/>
        /// |**Bulgarian**|`bg`|<br/>
        /// |**Bundeli**|`bns`|<br/>
        /// |**Buriat**|`bua`|<br/>
        /// |**Camling**|`rab`|<br/>
        /// |**Catalan**|`ca`|<br/>
        /// |**Cebuano**|`ceb`|<br/>
        /// |**Chamorro**|`ch`|<br/>
        /// |**Chechen**|`ce`|<br/>
        /// |**Chhattisgarhi**|`hne`|<br/>
        /// |**Chinese**|`zh`|<br/>
        /// |**Cornish**|`kw`|<br/>
        /// |**Corsican**|`co`|<br/>
        /// |**Crimean Tatar**|`crh`|<br/>
        /// |**Croatian**|`hr`|<br/>
        /// |**Czech**|`cs`|<br/>
        /// |**Danish**|`da`|<br/>
        /// |**Dargwa**|`dar`|<br/>
        /// |**Dari**|`prs`|<br/>
        /// |**Dhimal**|`dhi`|<br/>
        /// |**Dogri (macrolanguage)**|`doi`|<br/>
        /// |**Dutch**|`nl`|<br/>
        /// |**English**|`en`|<br/>
        /// |**Erzya**|`myv`|<br/>
        /// |**Estonian**|`et`|<br/>
        /// |**Faroese**|`fo`|<br/>
        /// |**Fijian**|`fj`|<br/>
        /// |**Filipino**|`fil`|<br/>
        /// |**Finnish**|`fi`|<br/>
        /// |**French**|`fr`|<br/>
        /// |**Friulian**|`fur`|<br/>
        /// |**Gagauz**|`gag`|<br/>
        /// |**Galician**|`gl`|<br/>
        /// |**German**|`de`|<br/>
        /// |**Gilbertese**|`gil`|<br/>
        /// |**Goan Konkani**|`gom`|<br/>
        /// |**Gondi**|`gon`|<br/>
        /// |**Gurung**|`gvr`|<br/>
        /// |**Haitian**|`ht`|<br/>
        /// |**Halbi**|`hlb`|<br/>
        /// |**Hani**|`hni`|<br/>
        /// |**Haryanvi**|`bgc`|<br/>
        /// |**Hawaiian**|`haw`|<br/>
        /// |**Hindi**|`hi`|<br/>
        /// |**Hmong Daw**|`mww`|<br/>
        /// |**Ho**|`hoc`|<br/>
        /// |**Hungarian**|`hu`|<br/>
        /// |**Icelandic**|`is`|<br/>
        /// |**Inari Sami**|`smn`|<br/>
        /// |**Indonesian**|`id`|<br/>
        /// |**Ingush**|`inh`|<br/>
        /// |**Interlingua (International Auxiliary Language Association)**|`ia`|<br/>
        /// |**Inuktitut**|`iu`|<br/>
        /// |**Irish**|`ga`|<br/>
        /// |**Italian**|`it`|<br/>
        /// |**Japanese**|`ja`|<br/>
        /// |**Jaunsari**|`jns`|<br/>
        /// |**Javanese**|`jv`|<br/>
        /// |**K'iche'**|`quc`|<br/>
        /// |**Kabardian**|`kbd`|<br/>
        /// |**Kabuverdianu**|`kea`|<br/>
        /// |**Kachin**|`kac`|<br/>
        /// |**Kalaallisut**|`kl`|<br/>
        /// |**Kangri**|`xnr`|<br/>
        /// |**Kara-Kalpak**|`kaa`|<br/>
        /// |**Karachay-Balkar**|`krc`|<br/>
        /// |**Kashubian**|`csb`|<br/>
        /// |**Kazakh**|`kk`|<br/>
        /// |**Khaling**|`klr`|<br/>
        /// |**Khasi**|`kha`|<br/>
        /// |**Kirghiz**|`ky`|<br/>
        /// |**Korean**|`ko`|<br/>
        /// |**Korku**|`kfq`|<br/>
        /// |**Koryak**|`kpy`|<br/>
        /// |**Kosraean**|`kos`|<br/>
        /// |**Kumarbhag Paharia**|`kmj`|<br/>
        /// |**Kumyk**|`kum`|<br/>
        /// |**Kurdish**|`ku`|<br/>
        /// |**Kurukh**|`kru`|<br/>
        /// |**Kölsch**|`ksh`|<br/>
        /// |**Lak**|`lbe`|<br/>
        /// |**Lakota**|`lkt`|<br/>
        /// |**Latin**|`la`|<br/>
        /// |**Latvian**|`lv`|<br/>
        /// |**Lezghian**|`lez`|<br/>
        /// |**Lithuanian**|`lt`|<br/>
        /// |**Lower Sorbian**|`dsb`|<br/>
        /// |**Lule Sami**|`smj`|<br/>
        /// |**Luxembourgish**|`lb`|<br/>
        /// |**Mahasu Pahari**|`bfz`|<br/>
        /// |**Maithili**|`mai`|<br/>
        /// |**Malay (macrolanguage)**|`ms`|<br/>
        /// |**Maltese**|`mt`|<br/>
        /// |**Manx**|`gv`|<br/>
        /// |**Maori**|`mi`|<br/>
        /// |**Marathi**|`mr`|<br/>
        /// |**Marshallese**|`mh`|<br/>
        /// |**Mongolian**|`mn`|<br/>
        /// |**Montenegrin**|`cnr`|<br/>
        /// |**Neapolitan**|`nap`|<br/>
        /// |**Nepali (macrolanguage)**|`ne`|<br/>
        /// |**Newari**|`new`|<br/>
        /// |**Niuean**|`niu`|<br/>
        /// |**Nogai**|`nog`|<br/>
        /// |**Northern Sami**|`se`|<br/>
        /// |**Norwegian**|`no`|<br/>
        /// |**Occitan (post 1500)**|`oc`|<br/>
        /// |**Old English (ca. 450-1100)**|`ang`|<br/>
        /// |**Ossetian**|`os`|<br/>
        /// |**Pali**|`pi`|<br/>
        /// |**Panjabi**|`pa`|<br/>
        /// |**Persian**|`fa`|<br/>
        /// |**Polish**|`pl`|<br/>
        /// |**Portuguese**|`pt`|<br/>
        /// |**Pushto**|`ps`|<br/>
        /// |**Romanian**|`ro`|<br/>
        /// |**Romansh**|`rm`|<br/>
        /// |**Russian**|`ru`|<br/>
        /// |**Sadri**|`sck`|<br/>
        /// |**Samoan**|`sm`|<br/>
        /// |**Sanskrit**|`sa`|<br/>
        /// |**Santali**|`sat`|<br/>
        /// |**Scots**|`sco`|<br/>
        /// |**Scottish Gaelic**|`gd`|<br/>
        /// |**Serbian**|`sr`|<br/>
        /// |**Sherpa**|`xsr`|<br/>
        /// |**Sirmauri**|`srx`|<br/>
        /// |**Skolt Sami**|`sms`|<br/>
        /// |**Slovak**|`sk`|<br/>
        /// |**Slovenian**|`sl`|<br/>
        /// |**Somali**|`so`|<br/>
        /// |**Southern Sami**|`sma`|<br/>
        /// |**Spanish**|`es`|<br/>
        /// |**Swahili (macrolanguage)**|`sw`|<br/>
        /// |**Swedish**|`sv`|<br/>
        /// |**Tabassaran**|`tab`|<br/>
        /// |**Tagalog**|`tl`|<br/>
        /// |**Tajik**|`tg`|<br/>
        /// |**Tatar**|`tt`|<br/>
        /// |**Tetum**|`tet`|<br/>
        /// |**Thangmi**|`thf`|<br/>
        /// |**Tonga (Tonga Islands)**|`to`|<br/>
        /// |**Turkish**|`tr`|<br/>
        /// |**Turkmen**|`tk`|<br/>
        /// |**Tuvinian**|`tyv`|<br/>
        /// |**Uighur**|`ug`|<br/>
        /// |**Ukrainian**|`uk`|<br/>
        /// |**Upper Sorbian**|`hsb`|<br/>
        /// |**Urdu**|`ur`|<br/>
        /// |**Uzbek**|`uz`|<br/>
        /// |**Vietnamese**|`vi`|<br/>
        /// |**Volapük**|`vo`|<br/>
        /// |**Walser**|`wae`|<br/>
        /// |**Welsh**|`cy`|<br/>
        /// |**Western Frisian**|`fy`|<br/>
        /// |**Yucateco**|`yua`|<br/>
        /// |**Zhuang**|`za`|<br/>
        /// |**Zulu**|`zu`|<br/>
        /// &lt;/details&gt;&lt;details&gt;&lt;summary&gt;Supported Detailed Languages&lt;/summary&gt;<br/>
        /// |Name|Value|<br/>
        /// |----|-----|<br/>
        /// |**Auto detection**|`auto-detect`|<br/>
        /// |**Arabic (Pseudo-Accents)**|`ar-XA`|<br/>
        /// |**Belarusian**|`be-cyrl`|<br/>
        /// |**Belarusian (Latin)**|`be-latn`|<br/>
        /// |**Chinese (China)**|`zh-CN`|<br/>
        /// |**Chinese (Simplified)**|`zh-Hans`|<br/>
        /// |**Chinese (Taiwan)**|`zh-TW`|<br/>
        /// |**Chinese (Traditional)**|`zh-Hant`|<br/>
        /// |**Danish (Denmark)**|`da-DK`|<br/>
        /// |**Dutch (Netherlands)**|`nl-NL`|<br/>
        /// |**English (United States)**|`en-US`|<br/>
        /// |**Finnish (Finland)**|`fi-FI`|<br/>
        /// |**French (France)**|`fr-FR`|<br/>
        /// |**German (Germany)**|`de-DE`|<br/>
        /// |**Hungarian (Hungary)**|`hu-HU`|<br/>
        /// |**Italian (Italy)**|`it-IT`|<br/>
        /// |**Japanese (Japan)**|`ja-JP`|<br/>
        /// |**Kara-Kalpak (Cyrillic)**|`kaa-Cyrl`|<br/>
        /// |**Kazakh**|`kk-cyrl`|<br/>
        /// |**Kazakh (Latin)**|`kk-latn`|<br/>
        /// |**Korean (South Korea)**|`ko-KR`|<br/>
        /// |**Kurdish (Arabic)**|`ku-arab`|<br/>
        /// |**Kurdish (Latin)**|`ku-latn`|<br/>
        /// |**Polish**|`pl-PO`|<br/>
        /// |**Portuguese (Portugal)**|`pt-PT`|<br/>
        /// |**Region: Czechia**|`cz-CZ`|<br/>
        /// |**Region: Greece**|`gr-GR`|<br/>
        /// |**Russian (Russia)**|`ru-RU`|<br/>
        /// |**Serbian (Cyrillic, Montenegro)**|`sr-Cyrl-ME`|<br/>
        /// |**Serbian (Latin)**|`sr-latn`|<br/>
        /// |**Serbian (Latin, Montenegro)**|`sr-Latn-ME`|<br/>
        /// |**Spanish (Spain)**|`es-ES`|<br/>
        /// |**Swedish (Sweden)**|`sv-SE`|<br/>
        /// |**Turkish (Türkiye)**|`tr-TR`|<br/>
        /// |**Uzbek (Arabic)**|`uz-arab`|<br/>
        /// |**Uzbek (Cyrillic)**|`uz-cyrl`|<br/>
        /// &lt;/details&gt;&lt;a href='https://old-app.edenai.run/v2/models?technology=ocr-ocr' target='_blank' rel='noopener noreferrer' &gt;&lt;h4&gt;Supported Models&lt;/h4&gt;&lt;/a&gt;<br/>
        /// &lt;details&gt;&lt;summary&gt;Default Models&lt;/summary&gt;<br/>
        /// |Name|Value|<br/>
        /// |----|-----|<br/>
        /// |**ionos**|`lightonai/LightOnOCR-2-1B`|<br/>
        /// &lt;/details&gt;
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::EdenAI.ApiException"></exception>
        public async global::System.Threading.Tasks.Task<global::EdenAI.AutoSDKHttpResponse<global::EdenAI.OcrocrResponseModel>> OcrOcrOcrCreateAsResponseAsync(

            global::EdenAI.OcrocrOcrRequest request,
            global::EdenAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default)
        {
            request = request ?? throw new global::System.ArgumentNullException(nameof(request));

            PrepareArguments(
                client: HttpClient);
            PrepareOcrOcrOcrCreateArguments(
                httpClient: HttpClient,
                request: request);


            var __authorizations = global::EdenAI.EndPointSecurityResolver.ResolveAuthorizations(
                availableAuthorizations: Authorizations,
                securityRequirements: s_OcrOcrOcrCreateSecurityRequirements,
                operationName: "OcrOcrOcrCreateAsync");

            using var __timeoutCancellationTokenSource = global::EdenAI.AutoSDKRequestOptionsSupport.CreateTimeoutCancellationTokenSource(
                clientOptions: Options,
                requestOptions: requestOptions,
                cancellationToken: cancellationToken);
            var __effectiveCancellationToken = __timeoutCancellationTokenSource?.Token ?? cancellationToken;
            var __effectiveReadResponseAsString = global::EdenAI.AutoSDKRequestOptionsSupport.GetReadResponseAsString(
                clientOptions: Options,
                requestOptions: requestOptions,
                fallbackValue: ReadResponseAsString);
            var __maxAttempts = global::EdenAI.AutoSDKRequestOptionsSupport.GetMaxAttempts(
                clientOptions: Options,
                requestOptions: requestOptions,
                supportsRetry: false);

            global::System.Net.Http.HttpRequestMessage __CreateHttpRequest()
            {

                            var __pathBuilder = new global::EdenAI.PathBuilder(
                                path: "/ocr/ocr/",
                                baseUri: HttpClient.BaseAddress);
                            var __path = __pathBuilder.ToString();
                __path = global::EdenAI.AutoSDKRequestOptionsSupport.AppendQueryParameters(
                    path: __path,
                    clientParameters: Options.QueryParameters,
                    requestParameters: requestOptions?.QueryParameters);
                var __httpRequest = new global::System.Net.Http.HttpRequestMessage(
                    method: global::System.Net.Http.HttpMethod.Post,
                    requestUri: new global::System.Uri(__path, global::System.UriKind.RelativeOrAbsolute));
#if NET6_0_OR_GREATER
                __httpRequest.Version = global::System.Net.HttpVersion.Version11;
                __httpRequest.VersionPolicy = global::System.Net.Http.HttpVersionPolicy.RequestVersionOrHigher;
#endif

            foreach (var __authorization in __authorizations)
            {
                if (__authorization.Type == "Http" ||
                    __authorization.Type == "OAuth2" ||
                    __authorization.Type == "OpenIdConnect")
                {
                    __httpRequest.Headers.Authorization = new global::System.Net.Http.Headers.AuthenticationHeaderValue(
                        scheme: __authorization.Name,
                        parameter: __authorization.Value);
                }
                else if (__authorization.Type == "ApiKey" &&
                         __authorization.Location == "Header")
                {
                    __httpRequest.Headers.Add(__authorization.Name, __authorization.Value);
                }
            }

                            var __httpRequestContent = new global::System.Net.Http.MultipartFormDataContent();
                            if (request.Settings != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.Settings ?? string.Empty),
                                    name: "\"settings\"");

                            }
                            __httpRequestContent.Add(
                                content: new global::System.Net.Http.StringContent($"[{string.Join(",", global::System.Linq.Enumerable.Select(request.Providers, x => x))}]"),
                                name: "\"providers\"");

                            if (request.FallbackProviders != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent($"[{string.Join(",", global::System.Linq.Enumerable.Select(request.FallbackProviders!, x => x))}]"),
                                    name: "\"fallback_providers\"");

                            }
                            if (request.ResponseAsDict != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((global::System.Convert.ToString(request.ResponseAsDict, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty).ToLowerInvariant()),
                                    name: "\"response_as_dict\"");

                            }
                            if (request.AttributesAsList != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((global::System.Convert.ToString(request.AttributesAsList, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty).ToLowerInvariant()),
                                    name: "\"attributes_as_list\"");

                            }
                            if (request.ShowBase64 != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((global::System.Convert.ToString(request.ShowBase64, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty).ToLowerInvariant()),
                                    name: "\"show_base_64\"");

                            }
                            if (request.ShowOriginalResponse != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((global::System.Convert.ToString(request.ShowOriginalResponse, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty).ToLowerInvariant()),
                                    name: "\"show_original_response\"");

                            }
                            if (request.File != default)
                            {

                                var __contentFile = new global::System.Net.Http.ByteArrayContent(request.File ?? global::System.Array.Empty<byte>());
                                __contentFile.Headers.ContentType = new global::System.Net.Http.Headers.MediaTypeHeaderValue(
                                    request.Filename is null
                                        ? "application/octet-stream"
                                        : (global::System.IO.Path.GetExtension(request.Filename) ?? string.Empty).ToLowerInvariant() switch
                                        {
                                            ".aac" => "audio/aac",
                                            ".flac" => "audio/flac",
                                            ".gif" => "image/gif",
                                            ".jpeg" => "image/jpeg",
                                            ".jpg" => "image/jpeg",
                                            ".json" => "application/json",
                                            ".m4a" => "audio/mp4",
                                            ".mp3" => "audio/mpeg",
                                            ".mp4" => "video/mp4",
                                            ".mpeg" => "audio/mpeg",
                                            ".mpga" => "audio/mpeg",
                                            ".oga" => "audio/ogg",
                                            ".ogg" => "audio/ogg",
                                            ".opus" => "audio/ogg",
                                            ".pdf" => "application/pdf",
                                            ".png" => "image/png",
                                            ".txt" => "text/plain",
                                            ".wav" => "audio/wav",
                                            ".weba" => "audio/webm",
                                            ".webm" => "video/webm",
                                            ".webp" => "image/webp",
                                            _ => "application/octet-stream",
                                        });
                                __httpRequestContent.Add(
                                    content: __contentFile,
                                    name: "\"file\"",
                                    fileName: request.Filename != null ? $"\"{request.Filename}\"" : string.Empty);
                                if (__contentFile.Headers.ContentDisposition != null)
                                {
                                    __contentFile.Headers.ContentDisposition.FileNameStar = null;
                                }

                            }
                            if (request.FileUrl != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.FileUrl ?? string.Empty),
                                    name: "\"file_url\"");

                            }
                            if (request.FilePassword != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.FilePassword ?? string.Empty),
                                    name: "\"file_password\"");

                            }
                            if (request.Language != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.Language ?? string.Empty),
                                    name: "\"language\"");

                            }

                            __httpRequest.Content = __httpRequestContent;

                global::EdenAI.AutoSDKRequestOptionsSupport.ApplyHeaders(
                    request: __httpRequest,
                    clientHeaders: Options.Headers,
                    requestHeaders: requestOptions?.Headers);

                PrepareRequest(
                    client: HttpClient,
                    request: __httpRequest);
                PrepareOcrOcrOcrCreateRequest(
                    httpClient: HttpClient,
                    httpRequestMessage: __httpRequest,
                    request: request);

                return __httpRequest;
            }

            global::System.Net.Http.HttpRequestMessage? __httpRequest = null;
            global::System.Net.Http.HttpResponseMessage? __response = null;
            var __attemptNumber = 0;
            try
            {
                for (var __attempt = 1; __attempt <= __maxAttempts; __attempt++)
                {
                    __attemptNumber = __attempt;
                    __httpRequest = __CreateHttpRequest();
                    await global::EdenAI.AutoSDKRequestOptionsSupport.OnBeforeRequestAsync(
                            clientOptions: Options,
                            context: global::EdenAI.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "OcrOcrOcrCreate",
                                methodName: "OcrOcrOcrCreateAsync",
                                pathTemplate: "\"/ocr/ocr/\"",
                                httpMethod: "POST",
                                baseUri: BaseUri,
                                request: __httpRequest ?? throw new global::System.InvalidOperationException("The HTTP request was not created before invoking a request hook."),
                                response: null,
                                exception: null,
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                attempt: __attempt,
                                maxAttempts: __maxAttempts,
                                willRetry: false,
                                retryDelay: null,
                                retryReason: global::System.String.Empty,
                                cancellationToken: __effectiveCancellationToken)).ConfigureAwait(false);
                    try
                    {
                        __response = await HttpClient.SendAsync(
                request: __httpRequest,
                completionOption: global::EdenAI.AutoSDKRequestOptionsSupport.GetCompletionOption(clientOptions: Options, requestOptions: requestOptions, fallbackValue: global::System.Net.Http.HttpCompletionOption.ResponseContentRead),
                cancellationToken: __effectiveCancellationToken).ConfigureAwait(false);
                    }
                    catch (global::System.Net.Http.HttpRequestException __exception)
                    {
                        var __retryDelay = global::EdenAI.AutoSDKRequestOptionsSupport.GetRetryDelay(
                            clientOptions: Options,
                            requestOptions: requestOptions,
                            response: null,
                            attempt: __attempt);
                        var __willRetry = __attempt < __maxAttempts && !__effectiveCancellationToken.IsCancellationRequested;
                        await global::EdenAI.AutoSDKRequestOptionsSupport.OnAfterErrorAsync(
                            clientOptions: Options,
                            context: global::EdenAI.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "OcrOcrOcrCreate",
                                methodName: "OcrOcrOcrCreateAsync",
                                pathTemplate: "\"/ocr/ocr/\"",
                                httpMethod: "POST",
                                baseUri: BaseUri,
                                request: __httpRequest ?? throw new global::System.InvalidOperationException("The HTTP request was not created before invoking a request hook."),
                                response: null,
                                exception: __exception,
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                attempt: __attempt,
                                maxAttempts: __maxAttempts,
                                willRetry: __willRetry,
                                retryDelay: __willRetry ? __retryDelay : (global::System.TimeSpan?)null,
                                retryReason: "exception",
                                cancellationToken: __effectiveCancellationToken)).ConfigureAwait(false);
                        if (!__willRetry)
                        {
                            throw;
                        }

                        __httpRequest.Dispose();
                        __httpRequest = null;
                        await global::EdenAI.AutoSDKRequestOptionsSupport.DelayBeforeRetryAsync(
                            retryDelay: __retryDelay,
                            cancellationToken: __effectiveCancellationToken).ConfigureAwait(false);
                        continue;
                    }

                    if (__response != null &&
                        (requestOptions?.OnResponseHeadersAsync is not null ||
                         Options.OnResponseHeadersAsync is not null))
                    {
                        try
                        {
                            await global::EdenAI.AutoSDKRequestOptionsSupport.OnResponseHeadersAsync(
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                response: __response,
                                cancellationToken: __effectiveCancellationToken).ConfigureAwait(false);
                        }
                        catch
                        {
                            __response.Dispose();
                            __response = null;
                            throw;
                        }
                    }

                    if (__response != null &&
                        __attempt < __maxAttempts &&
                        global::EdenAI.AutoSDKRequestOptionsSupport.ShouldRetryStatusCode(__response.StatusCode))
                    {
                        var __retryDelay = global::EdenAI.AutoSDKRequestOptionsSupport.GetRetryDelay(
                            clientOptions: Options,
                            requestOptions: requestOptions,
                            response: __response,
                            attempt: __attempt);
                        await global::EdenAI.AutoSDKRequestOptionsSupport.OnAfterErrorAsync(
                            clientOptions: Options,
                            context: global::EdenAI.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "OcrOcrOcrCreate",
                                methodName: "OcrOcrOcrCreateAsync",
                                pathTemplate: "\"/ocr/ocr/\"",
                                httpMethod: "POST",
                                baseUri: BaseUri,
                                request: __httpRequest ?? throw new global::System.InvalidOperationException("The HTTP request was not created before invoking a request hook."),
                                response: __response,
                                exception: null,
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                attempt: __attempt,
                                maxAttempts: __maxAttempts,
                                willRetry: true,
                                retryDelay: __retryDelay,
                                retryReason: "status:" + ((int)__response.StatusCode).ToString(global::System.Globalization.CultureInfo.InvariantCulture),
                                cancellationToken: __effectiveCancellationToken)).ConfigureAwait(false);
                        __response.Dispose();
                        __response = null;
                        __httpRequest.Dispose();
                        __httpRequest = null;
                        await global::EdenAI.AutoSDKRequestOptionsSupport.DelayBeforeRetryAsync(
                            retryDelay: __retryDelay,
                            cancellationToken: __effectiveCancellationToken).ConfigureAwait(false);
                        continue;
                    }

                    break;
                }

                if (__response == null)
                {
                    throw new global::System.InvalidOperationException("No response received.");
                }

                using (__response)
                {

                ProcessResponse(
                    client: HttpClient,
                    response: __response);
                ProcessOcrOcrOcrCreateResponse(
                    httpClient: HttpClient,
                    httpResponseMessage: __response);
                if (__response.IsSuccessStatusCode)
                {
                    await global::EdenAI.AutoSDKRequestOptionsSupport.OnAfterSuccessAsync(
                            clientOptions: Options,
                            context: global::EdenAI.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "OcrOcrOcrCreate",
                                methodName: "OcrOcrOcrCreateAsync",
                                pathTemplate: "\"/ocr/ocr/\"",
                                httpMethod: "POST",
                                baseUri: BaseUri,
                                request: __httpRequest ?? throw new global::System.InvalidOperationException("The HTTP request was not created before invoking a request hook."),
                                response: __response,
                                exception: null,
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                attempt: __attemptNumber,
                                maxAttempts: __maxAttempts,
                                willRetry: false,
                                retryDelay: null,
                                retryReason: global::System.String.Empty,
                                cancellationToken: __effectiveCancellationToken)).ConfigureAwait(false);
                }
                else
                {
                    await global::EdenAI.AutoSDKRequestOptionsSupport.OnAfterErrorAsync(
                            clientOptions: Options,
                            context: global::EdenAI.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "OcrOcrOcrCreate",
                                methodName: "OcrOcrOcrCreateAsync",
                                pathTemplate: "\"/ocr/ocr/\"",
                                httpMethod: "POST",
                                baseUri: BaseUri,
                                request: __httpRequest ?? throw new global::System.InvalidOperationException("The HTTP request was not created before invoking a request hook."),
                                response: __response,
                                exception: null,
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                attempt: __attemptNumber,
                                maxAttempts: __maxAttempts,
                                willRetry: false,
                                retryDelay: null,
                                retryReason: global::System.String.Empty,
                                cancellationToken: __effectiveCancellationToken)).ConfigureAwait(false);
                }
                            //
                            if ((int)__response.StatusCode == 400)
                            {
                                string? __content_400 = null;
                                global::System.Exception? __exception_400 = null;
                                global::EdenAI.BadRequest? __value_400 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_400 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                        __value_400 = __content_400 is not { Length: > 0 } ? null : global::EdenAI.BadRequest.FromJson(__content_400, JsonSerializerContext);
                                    }
                                    else
                                    {
                                        __content_400 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);

                                        __value_400 = __content_400 is not { Length: > 0 } ? null : global::EdenAI.BadRequest.FromJson(__content_400, JsonSerializerContext);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_400 = __ex;
                                }


                                throw global::EdenAI.ApiException<global::EdenAI.BadRequest>.Create(
                                    statusCode: __response.StatusCode,
                                    message: __content_400 is { Length: > 0 } ? __content_400 : __response.ReasonPhrase ?? string.Empty,
                                    innerException: __exception_400,
                                    responseBody: __content_400,
                                    responseObject: __value_400,
                                    responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                        __response.Headers,
                                        h => h.Key,
                                        h => h.Value));
                            }
                            //
                            if ((int)__response.StatusCode == 500)
                            {
                                string? __content_500 = null;
                                global::System.Exception? __exception_500 = null;
                                global::EdenAI.Error? __value_500 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_500 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                        __value_500 = __content_500 is not { Length: > 0 } ? null : global::EdenAI.Error.FromJson(__content_500, JsonSerializerContext);
                                    }
                                    else
                                    {
                                        __content_500 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);

                                        __value_500 = __content_500 is not { Length: > 0 } ? null : global::EdenAI.Error.FromJson(__content_500, JsonSerializerContext);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_500 = __ex;
                                }


                                throw global::EdenAI.ApiException<global::EdenAI.Error>.Create(
                                    statusCode: __response.StatusCode,
                                    message: __content_500 is { Length: > 0 } ? __content_500 : __response.ReasonPhrase ?? string.Empty,
                                    innerException: __exception_500,
                                    responseBody: __content_500,
                                    responseObject: __value_500,
                                    responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                        __response.Headers,
                                        h => h.Key,
                                        h => h.Value));
                            }
                            //
                            if ((int)__response.StatusCode == 403)
                            {
                                string? __content_403 = null;
                                global::System.Exception? __exception_403 = null;
                                global::EdenAI.Error? __value_403 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_403 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                        __value_403 = __content_403 is not { Length: > 0 } ? null : global::EdenAI.Error.FromJson(__content_403, JsonSerializerContext);
                                    }
                                    else
                                    {
                                        __content_403 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);

                                        __value_403 = __content_403 is not { Length: > 0 } ? null : global::EdenAI.Error.FromJson(__content_403, JsonSerializerContext);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_403 = __ex;
                                }


                                throw global::EdenAI.ApiException<global::EdenAI.Error>.Create(
                                    statusCode: __response.StatusCode,
                                    message: __content_403 is { Length: > 0 } ? __content_403 : __response.ReasonPhrase ?? string.Empty,
                                    innerException: __exception_403,
                                    responseBody: __content_403,
                                    responseObject: __value_403,
                                    responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                        __response.Headers,
                                        h => h.Key,
                                        h => h.Value));
                            }
                            //
                            if ((int)__response.StatusCode == 404)
                            {
                                string? __content_404 = null;
                                global::System.Exception? __exception_404 = null;
                                global::EdenAI.NotFoundResponse? __value_404 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_404 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                        __value_404 = __content_404 is not { Length: > 0 } ? null : global::EdenAI.NotFoundResponse.FromJson(__content_404, JsonSerializerContext);
                                    }
                                    else
                                    {
                                        __content_404 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);

                                        __value_404 = __content_404 is not { Length: > 0 } ? null : global::EdenAI.NotFoundResponse.FromJson(__content_404, JsonSerializerContext);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_404 = __ex;
                                }


                                throw global::EdenAI.ApiException<global::EdenAI.NotFoundResponse>.Create(
                                    statusCode: __response.StatusCode,
                                    message: __content_404 is { Length: > 0 } ? __content_404 : __response.ReasonPhrase ?? string.Empty,
                                    innerException: __exception_404,
                                    responseBody: __content_404,
                                    responseObject: __value_404,
                                    responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                        __response.Headers,
                                        h => h.Key,
                                        h => h.Value));
                            }

                            if (__effectiveReadResponseAsString)
                            {
                                var __content = await __response.Content.ReadAsStringAsync(
                #if NET5_0_OR_GREATER
                                    __effectiveCancellationToken
                #endif
                                ).ConfigureAwait(false);

                                ProcessResponseContent(
                                    client: HttpClient,
                                    response: __response,
                                    content: ref __content);
                                ProcessOcrOcrOcrCreateResponseContent(
                                    httpClient: HttpClient,
                                    httpResponseMessage: __response,
                                    content: ref __content);

                                try
                                {
                                    __response.EnsureSuccessStatusCode();

                                    var __value = global::EdenAI.OcrocrResponseModel.FromJson(__content, JsonSerializerContext) ??
                                        throw new global::System.InvalidOperationException($"Response deserialization failed for \"{__content}\" ");
                                    return new global::EdenAI.AutoSDKHttpResponse<global::EdenAI.OcrocrResponseModel>(
                                        statusCode: __response.StatusCode,
                                        headers: global::EdenAI.AutoSDKHttpResponse.CreateHeaders(__response),
                                        requestUri: __response.RequestMessage?.RequestUri,
                                        body: __value);
                                }
                                catch (global::System.Exception __ex)
                                {
                                    throw global::EdenAI.ApiException.Create(
                                        statusCode: __response.StatusCode,
                                        message: __content is { Length: > 0 } ? __content : __response.ReasonPhrase ?? string.Empty,
                                        innerException: __ex,
                                        responseBody: __content,
                                        responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                            __response.Headers,
                                            h => h.Key,
                                            h => h.Value));
                                }
                            }
                            else
                            {
                                try
                                {
                                    __response.EnsureSuccessStatusCode();
                                    using var __content = await __response.Content.ReadAsStreamAsync(
                #if NET5_0_OR_GREATER
                                        __effectiveCancellationToken
                #endif
                                    ).ConfigureAwait(false);

                                    var __value = await global::EdenAI.OcrocrResponseModel.FromJsonStreamAsync(__content, JsonSerializerContext).ConfigureAwait(false) ??
                                        throw new global::System.InvalidOperationException("Response deserialization failed.");
                                    return new global::EdenAI.AutoSDKHttpResponse<global::EdenAI.OcrocrResponseModel>(
                                        statusCode: __response.StatusCode,
                                        headers: global::EdenAI.AutoSDKHttpResponse.CreateHeaders(__response),
                                        requestUri: __response.RequestMessage?.RequestUri,
                                        body: __value);
                                }
                                catch (global::System.Exception __ex)
                                {
                                    string? __content = null;
                                    try
                                    {
                                        __content = await __response.Content.ReadAsStringAsync(
                #if NET5_0_OR_GREATER
                                            __effectiveCancellationToken
                #endif
                                        ).ConfigureAwait(false);
                                    }
                                    catch (global::System.Exception)
                                    {
                                    }

                                    throw global::EdenAI.ApiException.Create(
                                        statusCode: __response.StatusCode,
                                        message: __content is { Length: > 0 } ? __content : __response.ReasonPhrase ?? string.Empty,
                                        innerException: __ex,
                                        responseBody: __content,
                                        responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                            __response.Headers,
                                            h => h.Key,
                                            h => h.Value));
                                }
                            }

                }
            }
            finally
            {
                __httpRequest?.Dispose();
            }
        }
        /// <summary>
        /// OCR<br/>
        /// &lt;details&gt;&lt;summary&gt;&lt;strong style='color: #0072a3; cursor: pointer'&gt;Available Providers&lt;/strong&gt;&lt;/summary&gt;<br/>
        /// |Provider|Model|Version|Price|Billing unit|<br/>
        /// |----|----|-------|-----|------------|<br/>
        /// |**amazon**|-|`boto3 (v1.15.18)`|1.5 (per 1000 page)|1 page<br/>
        /// |**google**|-|`v1`|1.5 (per 1000 page)|1 page<br/>
        /// |**microsoft**|-|`v3.2`|1.0 (per 1000 page)|1 page<br/>
        /// |**sentisight**|-|`v3.3.1`|0.75 (per 1000 file)|1 file<br/>
        /// |**api4ai**|-|`v1.0.0`|3.0 (per 1000 request)|1 request<br/>
        /// |**mistral**|-|`v1`|4.4 (per 1000 page)|1 page<br/>
        /// |**mistral**|**mistral-ocr-2512**|`v1`|2.2 (per 1000 page)|None page<br/>
        /// |**mistral**|**mistral-ocr-3**|`v1`|2.2 (per 1000 page)|None page<br/>
        /// |**mistral**|**mistral-ocr-3-0**|`v1`|2.2 (per 1000 page)|None page<br/>
        /// |**mistral**|**mistral-ocr-4**|`v1`|4.4 (per 1000 page)|None page<br/>
        /// |**mistral**|**mistral-ocr-4-0**|`v1`|4.4 (per 1000 page)|None page<br/>
        /// |**mistral**|**mistral-ocr-4-1**|`v1`|4.4 (per 1000 page)|None page<br/>
        /// |**mistral**|**mistral-ocr-latest**|`v1`|4.4 (per 1000 page)|None page<br/>
        /// |**ionos**|-|`v1`|0.33 (per 1000000 token)|None token<br/>
        /// |**ionos**|**lightonai/LightOnOCR-2-1B**|`v1`|0.33 (per 1000000 token)|None token<br/>
        /// &lt;/details&gt;<br/>
        /// &lt;details&gt;&lt;summary&gt;Supported Languages&lt;/summary&gt;<br/>
        /// |Name|Value|<br/>
        /// |----|-----|<br/>
        /// |**Abaza**|`abq`|<br/>
        /// |**Adyghe**|`ady`|<br/>
        /// |**Afrikaans**|`af`|<br/>
        /// |**Albanian**|`sq`|<br/>
        /// |**Angika**|`anp`|<br/>
        /// |**Arabic**|`ar`|<br/>
        /// |**Assamese**|`as`|<br/>
        /// |**Asturian**|`ast`|<br/>
        /// |**Avaric**|`av`|<br/>
        /// |**Awadhi**|`awa`|<br/>
        /// |**Azerbaijani**|`az`|<br/>
        /// |**Bagheli**|`bfy`|<br/>
        /// |**Basque**|`eu`|<br/>
        /// |**Belarusian**|`be`|<br/>
        /// |**Bengali**|`bn`|<br/>
        /// |**Bhojpuri**|`bho`|<br/>
        /// |**Bihari languages**|`bh`|<br/>
        /// |**Bislama**|`bi`|<br/>
        /// |**Bodo (India)**|`brx`|<br/>
        /// |**Bosnian**|`bs`|<br/>
        /// |**Braj**|`bra`|<br/>
        /// |**Breton**|`br`|<br/>
        /// |**Bulgarian**|`bg`|<br/>
        /// |**Bundeli**|`bns`|<br/>
        /// |**Buriat**|`bua`|<br/>
        /// |**Camling**|`rab`|<br/>
        /// |**Catalan**|`ca`|<br/>
        /// |**Cebuano**|`ceb`|<br/>
        /// |**Chamorro**|`ch`|<br/>
        /// |**Chechen**|`ce`|<br/>
        /// |**Chhattisgarhi**|`hne`|<br/>
        /// |**Chinese**|`zh`|<br/>
        /// |**Cornish**|`kw`|<br/>
        /// |**Corsican**|`co`|<br/>
        /// |**Crimean Tatar**|`crh`|<br/>
        /// |**Croatian**|`hr`|<br/>
        /// |**Czech**|`cs`|<br/>
        /// |**Danish**|`da`|<br/>
        /// |**Dargwa**|`dar`|<br/>
        /// |**Dari**|`prs`|<br/>
        /// |**Dhimal**|`dhi`|<br/>
        /// |**Dogri (macrolanguage)**|`doi`|<br/>
        /// |**Dutch**|`nl`|<br/>
        /// |**English**|`en`|<br/>
        /// |**Erzya**|`myv`|<br/>
        /// |**Estonian**|`et`|<br/>
        /// |**Faroese**|`fo`|<br/>
        /// |**Fijian**|`fj`|<br/>
        /// |**Filipino**|`fil`|<br/>
        /// |**Finnish**|`fi`|<br/>
        /// |**French**|`fr`|<br/>
        /// |**Friulian**|`fur`|<br/>
        /// |**Gagauz**|`gag`|<br/>
        /// |**Galician**|`gl`|<br/>
        /// |**German**|`de`|<br/>
        /// |**Gilbertese**|`gil`|<br/>
        /// |**Goan Konkani**|`gom`|<br/>
        /// |**Gondi**|`gon`|<br/>
        /// |**Gurung**|`gvr`|<br/>
        /// |**Haitian**|`ht`|<br/>
        /// |**Halbi**|`hlb`|<br/>
        /// |**Hani**|`hni`|<br/>
        /// |**Haryanvi**|`bgc`|<br/>
        /// |**Hawaiian**|`haw`|<br/>
        /// |**Hindi**|`hi`|<br/>
        /// |**Hmong Daw**|`mww`|<br/>
        /// |**Ho**|`hoc`|<br/>
        /// |**Hungarian**|`hu`|<br/>
        /// |**Icelandic**|`is`|<br/>
        /// |**Inari Sami**|`smn`|<br/>
        /// |**Indonesian**|`id`|<br/>
        /// |**Ingush**|`inh`|<br/>
        /// |**Interlingua (International Auxiliary Language Association)**|`ia`|<br/>
        /// |**Inuktitut**|`iu`|<br/>
        /// |**Irish**|`ga`|<br/>
        /// |**Italian**|`it`|<br/>
        /// |**Japanese**|`ja`|<br/>
        /// |**Jaunsari**|`jns`|<br/>
        /// |**Javanese**|`jv`|<br/>
        /// |**K'iche'**|`quc`|<br/>
        /// |**Kabardian**|`kbd`|<br/>
        /// |**Kabuverdianu**|`kea`|<br/>
        /// |**Kachin**|`kac`|<br/>
        /// |**Kalaallisut**|`kl`|<br/>
        /// |**Kangri**|`xnr`|<br/>
        /// |**Kara-Kalpak**|`kaa`|<br/>
        /// |**Karachay-Balkar**|`krc`|<br/>
        /// |**Kashubian**|`csb`|<br/>
        /// |**Kazakh**|`kk`|<br/>
        /// |**Khaling**|`klr`|<br/>
        /// |**Khasi**|`kha`|<br/>
        /// |**Kirghiz**|`ky`|<br/>
        /// |**Korean**|`ko`|<br/>
        /// |**Korku**|`kfq`|<br/>
        /// |**Koryak**|`kpy`|<br/>
        /// |**Kosraean**|`kos`|<br/>
        /// |**Kumarbhag Paharia**|`kmj`|<br/>
        /// |**Kumyk**|`kum`|<br/>
        /// |**Kurdish**|`ku`|<br/>
        /// |**Kurukh**|`kru`|<br/>
        /// |**Kölsch**|`ksh`|<br/>
        /// |**Lak**|`lbe`|<br/>
        /// |**Lakota**|`lkt`|<br/>
        /// |**Latin**|`la`|<br/>
        /// |**Latvian**|`lv`|<br/>
        /// |**Lezghian**|`lez`|<br/>
        /// |**Lithuanian**|`lt`|<br/>
        /// |**Lower Sorbian**|`dsb`|<br/>
        /// |**Lule Sami**|`smj`|<br/>
        /// |**Luxembourgish**|`lb`|<br/>
        /// |**Mahasu Pahari**|`bfz`|<br/>
        /// |**Maithili**|`mai`|<br/>
        /// |**Malay (macrolanguage)**|`ms`|<br/>
        /// |**Maltese**|`mt`|<br/>
        /// |**Manx**|`gv`|<br/>
        /// |**Maori**|`mi`|<br/>
        /// |**Marathi**|`mr`|<br/>
        /// |**Marshallese**|`mh`|<br/>
        /// |**Mongolian**|`mn`|<br/>
        /// |**Montenegrin**|`cnr`|<br/>
        /// |**Neapolitan**|`nap`|<br/>
        /// |**Nepali (macrolanguage)**|`ne`|<br/>
        /// |**Newari**|`new`|<br/>
        /// |**Niuean**|`niu`|<br/>
        /// |**Nogai**|`nog`|<br/>
        /// |**Northern Sami**|`se`|<br/>
        /// |**Norwegian**|`no`|<br/>
        /// |**Occitan (post 1500)**|`oc`|<br/>
        /// |**Old English (ca. 450-1100)**|`ang`|<br/>
        /// |**Ossetian**|`os`|<br/>
        /// |**Pali**|`pi`|<br/>
        /// |**Panjabi**|`pa`|<br/>
        /// |**Persian**|`fa`|<br/>
        /// |**Polish**|`pl`|<br/>
        /// |**Portuguese**|`pt`|<br/>
        /// |**Pushto**|`ps`|<br/>
        /// |**Romanian**|`ro`|<br/>
        /// |**Romansh**|`rm`|<br/>
        /// |**Russian**|`ru`|<br/>
        /// |**Sadri**|`sck`|<br/>
        /// |**Samoan**|`sm`|<br/>
        /// |**Sanskrit**|`sa`|<br/>
        /// |**Santali**|`sat`|<br/>
        /// |**Scots**|`sco`|<br/>
        /// |**Scottish Gaelic**|`gd`|<br/>
        /// |**Serbian**|`sr`|<br/>
        /// |**Sherpa**|`xsr`|<br/>
        /// |**Sirmauri**|`srx`|<br/>
        /// |**Skolt Sami**|`sms`|<br/>
        /// |**Slovak**|`sk`|<br/>
        /// |**Slovenian**|`sl`|<br/>
        /// |**Somali**|`so`|<br/>
        /// |**Southern Sami**|`sma`|<br/>
        /// |**Spanish**|`es`|<br/>
        /// |**Swahili (macrolanguage)**|`sw`|<br/>
        /// |**Swedish**|`sv`|<br/>
        /// |**Tabassaran**|`tab`|<br/>
        /// |**Tagalog**|`tl`|<br/>
        /// |**Tajik**|`tg`|<br/>
        /// |**Tatar**|`tt`|<br/>
        /// |**Tetum**|`tet`|<br/>
        /// |**Thangmi**|`thf`|<br/>
        /// |**Tonga (Tonga Islands)**|`to`|<br/>
        /// |**Turkish**|`tr`|<br/>
        /// |**Turkmen**|`tk`|<br/>
        /// |**Tuvinian**|`tyv`|<br/>
        /// |**Uighur**|`ug`|<br/>
        /// |**Ukrainian**|`uk`|<br/>
        /// |**Upper Sorbian**|`hsb`|<br/>
        /// |**Urdu**|`ur`|<br/>
        /// |**Uzbek**|`uz`|<br/>
        /// |**Vietnamese**|`vi`|<br/>
        /// |**Volapük**|`vo`|<br/>
        /// |**Walser**|`wae`|<br/>
        /// |**Welsh**|`cy`|<br/>
        /// |**Western Frisian**|`fy`|<br/>
        /// |**Yucateco**|`yua`|<br/>
        /// |**Zhuang**|`za`|<br/>
        /// |**Zulu**|`zu`|<br/>
        /// &lt;/details&gt;&lt;details&gt;&lt;summary&gt;Supported Detailed Languages&lt;/summary&gt;<br/>
        /// |Name|Value|<br/>
        /// |----|-----|<br/>
        /// |**Auto detection**|`auto-detect`|<br/>
        /// |**Arabic (Pseudo-Accents)**|`ar-XA`|<br/>
        /// |**Belarusian**|`be-cyrl`|<br/>
        /// |**Belarusian (Latin)**|`be-latn`|<br/>
        /// |**Chinese (China)**|`zh-CN`|<br/>
        /// |**Chinese (Simplified)**|`zh-Hans`|<br/>
        /// |**Chinese (Taiwan)**|`zh-TW`|<br/>
        /// |**Chinese (Traditional)**|`zh-Hant`|<br/>
        /// |**Danish (Denmark)**|`da-DK`|<br/>
        /// |**Dutch (Netherlands)**|`nl-NL`|<br/>
        /// |**English (United States)**|`en-US`|<br/>
        /// |**Finnish (Finland)**|`fi-FI`|<br/>
        /// |**French (France)**|`fr-FR`|<br/>
        /// |**German (Germany)**|`de-DE`|<br/>
        /// |**Hungarian (Hungary)**|`hu-HU`|<br/>
        /// |**Italian (Italy)**|`it-IT`|<br/>
        /// |**Japanese (Japan)**|`ja-JP`|<br/>
        /// |**Kara-Kalpak (Cyrillic)**|`kaa-Cyrl`|<br/>
        /// |**Kazakh**|`kk-cyrl`|<br/>
        /// |**Kazakh (Latin)**|`kk-latn`|<br/>
        /// |**Korean (South Korea)**|`ko-KR`|<br/>
        /// |**Kurdish (Arabic)**|`ku-arab`|<br/>
        /// |**Kurdish (Latin)**|`ku-latn`|<br/>
        /// |**Polish**|`pl-PO`|<br/>
        /// |**Portuguese (Portugal)**|`pt-PT`|<br/>
        /// |**Region: Czechia**|`cz-CZ`|<br/>
        /// |**Region: Greece**|`gr-GR`|<br/>
        /// |**Russian (Russia)**|`ru-RU`|<br/>
        /// |**Serbian (Cyrillic, Montenegro)**|`sr-Cyrl-ME`|<br/>
        /// |**Serbian (Latin)**|`sr-latn`|<br/>
        /// |**Serbian (Latin, Montenegro)**|`sr-Latn-ME`|<br/>
        /// |**Spanish (Spain)**|`es-ES`|<br/>
        /// |**Swedish (Sweden)**|`sv-SE`|<br/>
        /// |**Turkish (Türkiye)**|`tr-TR`|<br/>
        /// |**Uzbek (Arabic)**|`uz-arab`|<br/>
        /// |**Uzbek (Cyrillic)**|`uz-cyrl`|<br/>
        /// &lt;/details&gt;&lt;a href='https://old-app.edenai.run/v2/models?technology=ocr-ocr' target='_blank' rel='noopener noreferrer' &gt;&lt;h4&gt;Supported Models&lt;/h4&gt;&lt;/a&gt;<br/>
        /// &lt;details&gt;&lt;summary&gt;Default Models&lt;/summary&gt;<br/>
        /// |Name|Value|<br/>
        /// |----|-----|<br/>
        /// |**ionos**|`lightonai/LightOnOCR-2-1B`|<br/>
        /// &lt;/details&gt;
        /// </summary>
        /// <param name="settings">
        /// A dictionnary or a json object to specify specific models to use for some providers.                      It can be in the following format: {"google" : "google_model", "ibm": "ibm_model"...}.<br/>
        ///                      <br/>
        /// Default Value: {}
        /// </param>
        /// <param name="providers">
        /// It can be one (ex: **'amazon'** or **'google'**) or multiple provider(s) (ex: **'amazon,microsoft,google'**)             that the data will be redirected to in order to get the processed results.             Providers can also be invoked with specific models (ex: providers: **'amazon/model1, amazon/model2, google/model3'**)
        /// </param>
        /// <param name="fallbackProviders">
        /// Providers in this list will be used as fallback if the call to provider in `providers` parameter fails.<br/>
        ///     To use this feature, you must input **only one** provider in the `providers` parameter. but you can put up to 5 fallbacks.<br/>
        /// They will be tried in the same order they are input, and it will stop to the first provider who doesn't fail.<br/>
        /// *Doesn't work with async subfeatures.*<br/>
        ///     <br/>
        /// Default Value: []
        /// </param>
        /// <param name="responseAsDict">
        /// Optional : When set to **true** (default), the response is an object of responses with providers names as keys :  <br/>
        ///                   ``` {"google" : { "status": "success", ... }, } ``` <br/>
        ///                 When set to **false** the response structure is a list of response objects :  <br/>
        ///                    ``` [{"status": "success", "provider": "google" ... }, ] ```. <br/>
        ///                   <br/>
        /// Default Value: true
        /// </param>
        /// <param name="attributesAsList">
        /// Optional : When set to **false** (default) the structure of the extracted items is list of objects having different attributes : <br/>
        ///      ```{'items': [{"attribute_1": "x1","attribute_2": "y2"}, ... ]}``` <br/>
        ///      When it is set to **true**, the response contains an object with each attribute as a list : <br/>
        ///      ```{ "attribute_1": ["x1","x2", ...], "attribute_2": [y1, y2, ...]}``` <br/>
        /// Default Value: false
        /// </param>
        /// <param name="showBase64">
        /// Default Value: true
        /// </param>
        /// <param name="showOriginalResponse">
        /// Optional : Shows the original response of the provider.<br/>
        ///         When set to **true**, a new attribute *original_response* will appear in the response object.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="file">
        /// File to analyse in binary format to be used with *content-type*: **multipart/form-data**  **Does not work with application/json !**
        /// </param>
        /// <param name="filename">
        /// File to analyse in binary format to be used with *content-type*: **multipart/form-data**  **Does not work with application/json !**
        /// </param>
        /// <param name="fileUrl">
        /// File **URL** to analyse to be used with with *content-type*: **application/json**.
        /// </param>
        /// <param name="filePassword">
        /// If your PDF file has a password, you can pass it here!
        /// </param>
        /// <param name="language">
        /// Language code of the language the document is written in (ex: fr (French), en (English), es (Spanish))
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        public async global::System.Threading.Tasks.Task<global::EdenAI.OcrocrResponseModel> OcrOcrOcrCreateAsync(
            global::System.Collections.Generic.IList<string> providers,
            string? settings = default,
            global::System.Collections.Generic.IList<string>? fallbackProviders = default,
            bool? responseAsDict = default,
            bool? attributesAsList = default,
            bool? showBase64 = default,
            bool? showOriginalResponse = default,
            byte[]? file = default,
            string? filename = default,
            string? fileUrl = default,
            string? filePassword = default,
            string? language = default,
            global::EdenAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default)
        {
            var __request = new global::EdenAI.OcrocrOcrRequest
            {
                Settings = settings,
                Providers = providers,
                FallbackProviders = fallbackProviders,
                ResponseAsDict = responseAsDict,
                AttributesAsList = attributesAsList,
                ShowBase64 = showBase64,
                ShowOriginalResponse = showOriginalResponse,
                File = file,
                Filename = filename,
                FileUrl = fileUrl,
                FilePassword = filePassword,
                Language = language,
            };

            return await OcrOcrOcrCreateAsync(
                request: __request,
                requestOptions: requestOptions,
                cancellationToken: cancellationToken).ConfigureAwait(false);
        }
    }
}