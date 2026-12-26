#nullable enable

#pragma warning disable CS0618 // Type or member is obsolete

namespace DeepL
{
    public partial interface ITranslateDocumentsClient
    {
        /// <summary>
        /// Upload and Translate a Document<br/>
        /// Upload a document for translation and receive a `document_id` and `document_key`. Use<br/>
        /// them to poll the document status and download the translated file. Translation is<br/>
        /// asynchronous: the upload response confirms the request, not a finished translation.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::DeepL.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::DeepL.TranslateDocumentResponse> TranslateDocumentAsync(

            global::DeepL.TranslateDocumentRequest request,
            global::DeepL.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Upload and Translate a Document<br/>
        /// Upload a document for translation and receive a `document_id` and `document_key`. Use<br/>
        /// them to poll the document status and download the translated file. Translation is<br/>
        /// asynchronous: the upload response confirms the request, not a finished translation.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::DeepL.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::DeepL.AutoSDKHttpResponse<global::DeepL.TranslateDocumentResponse>> TranslateDocumentAsResponseAsync(

            global::DeepL.TranslateDocumentRequest request,
            global::DeepL.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Upload and Translate a Document<br/>
        /// Upload a document for translation and receive a `document_id` and `document_key`. Use<br/>
        /// them to poll the document status and download the translated file. Translation is<br/>
        /// asynchronous: the upload response confirms the request, not a finished translation.
        /// </summary>
        /// <param name="sourceLang">
        /// Language of the text to be translated. If this parameter is omitted, the API will attempt to<br/>
        /// detect the language of the text and translate it.<br/>
        /// For the full list of supported source languages, see [supported languages](https://developers.deepl.com/docs/getting-started/supported-languages) or query the [`GET /v3/languages` endpoint](https://developers.deepl.com/docs/languages/using-the-languages-api).<br/>
        /// Example: EN
        /// </param>
        /// <param name="targetLang">
        /// The language into which the text should be translated.<br/>
        /// For the full list of supported target languages, see [supported languages](https://developers.deepl.com/docs/getting-started/supported-languages) or query the [`GET /v3/languages` endpoint](https://developers.deepl.com/docs/languages/using-the-languages-api).<br/>
        /// Example: DE
        /// </param>
        /// <param name="file">
        /// The document file to be translated. The file name should be included in this part's content disposition. As an alternative, the filename parameter can be used. The following file types and extensions are supported:<br/>
        ///   * `docx` - Microsoft Word Document<br/>
        ///   * `pptx` - Microsoft PowerPoint Document<br/>
        ///   * `xlsx` - Microsoft Excel Document<br/>
        ///   * `xlsm` - Microsoft Excel Macro-Enabled Workbook<br/>
        ///   * `pdf` - Portable Document Format<br/>
        ///   * `htm / html` - HTML Document<br/>
        ///   * `txt` - Plain Text Document<br/>
        ///   * `xlf / xliff` - XLIFF Document (versions 1.2, 2.0, and 2.1)<br/>
        ///   * `srt` - SRT Document<br/>
        ///   * `vtt` - WebVTT Subtitle Document<br/>
        ///   * `idml` - Adobe InDesign Markup Language<br/>
        ///   * `xml` - XML Document<br/>
        ///   * `json` - JSON Document<br/>
        ///   * `yaml / yml` - YAML Document<br/>
        ///   * `properties` - Java Properties Document<br/>
        ///   * `strings` - iOS/macOS Strings Document<br/>
        ///   * `md / markdown` - Markdown Document<br/>
        ///   * `dita` - DITA topic (Darwin Information Typing Architecture)<br/>
        ///   * `mif` - Adobe FrameMaker Interchange Format<br/>
        ///   * `zip` - SCORM Package (e-learning content)<br/>
        ///   * `odt` - OpenDocument Text Document<br/>
        ///   * `rtf` - Rich Text Format Document<br/>
        ///   * `resx` - .NET Resource Document<br/>
        ///   * `jpeg` / `jpg` / `png` - Image
        /// </param>
        /// <param name="filename">
        /// The name of the uploaded file. Can be used as an alternative to including the file name in the file part's content disposition.
        /// </param>
        /// <param name="outputFormat">
        /// File extension of desired format of translated file, for example: `docx`. If unspecified, by default the translated file will be in the same format as the input file.
        /// </param>
        /// <param name="inputConversionOptions">
        /// Comma-separated list of `key:value` conversion options, prefixed with a version, that control how the input document is converted before translation. For example: `version:1,suppress-image-types:all`.<br/>
        /// Supported keys:<br/>
        ///   * `suppress-image-types` - Leaves the specified types of images embedded in the document untranslated. The value is a hyphen-separated list of image content types (for example `logo-photo` suppresses logos and photos), or `all` to suppress every embedded image. Recognized image content types: `logo`, `icon`, `decorative`, `barcode`, `formula`, `signature`, `handwriting`, `stamp`, `screenshot`, `diagram`, `chart`, `photo`, `illustration`, `comic`, `music`, `infographic`, `table`, `text`, `other`, `unknown`. Only `pptx` documents support this key.<br/>
        ///   * `json-placeholders` - Controls how brace-delimited placeholders in `json` string values are handled. `protect` (the default) keeps identifier-shaped placeholders such as `{stars}` or `{{userName}}` verbatim so they are not translated; `translate` translates them along with the surrounding text. ICU MessageFormat skeletons such as `{count, plural, one {# item} other {# items}}` are always protected, with only the branch text translated, in both modes. Multi-word groups such as `{see note}` are treated as translatable text in both modes.<br/>
        /// For other file types this parameter is ignored. Unrecognized keys are ignored.<br/>
        /// Example: version:1,suppress-image-types:all
        /// </param>
        /// <param name="formality">
        /// Sets whether the translated text should lean towards formal or informal language.<br/>
        /// This feature is only available for certain target languages. Setting this parameter<br/>
        /// with a target language that does not support formality will fail, unless one of the<br/>
        /// `prefer_...` options are used.<br/>
        /// Possible options are:<br/>
        ///   * `default` (default)<br/>
        ///   * `more` - for a more formal language<br/>
        ///   * `less` - for a more informal language<br/>
        ///   * `prefer_more` - for a more formal language if available, otherwise fallback to default formality<br/>
        ///   * `prefer_less` - for a more informal language if available, otherwise fallback to default formality<br/>
        /// Default Value: default<br/>
        /// Example: prefer_more
        /// </param>
        /// <param name="glossaryId">
        /// A unique ID assigned to a glossary. To check glossary support for a language pair, call `GET /v3/languages?resource=translate_document` and verify the `glossary` feature key is present on both the source and target language.<br/>
        /// Requires the `source_lang` parameter. The request returns a `400` if `source_lang` is omitted.<br/>
        /// Cannot be used together with `glossary_ids`.<br/>
        /// Example: def3a26b-3e84-45b3-84ae-0c0aaf3525f7
        /// </param>
        /// <param name="glossaryIds">
        /// Comma-separated list of up to 5 glossary IDs to use for the translation. Each glossary's matching terms are applied to the translated document. May also be sent as a repeated parameter.<br/>
        /// Every listed glossary must contain a dictionary for the requested language pair.<br/>
        /// Requires the `source_lang` parameter. The request returns a `400` if `source_lang` is omitted.<br/>
        /// Cannot be used together with `glossary_id`.
        /// </param>
        /// <param name="styleId">
        /// Specify the [style rule list](/docs/customize/using-style-rules) to use for the translation.<br/>
        /// **Important:** The target language has to match the language of the style rule list. A list<br/>
        /// created for a root language (for example `en`) applies to that language and all of its variants<br/>
        /// (`EN-GB`, `EN-US`). A list created for a variant (for example `en-GB`) applies only when<br/>
        /// `target_lang` is that variant.<br/>
        /// Example: 7ff9bfd6-cd85-4190-8503-d6215a321519
        /// </param>
        /// <param name="translationMemoryId">
        /// A unique ID assigned to a translation memory.<br/>
        /// Example: a74d88fb-ed2a-4943-a664-a4512398b994
        /// </param>
        /// <param name="translationMemoryThreshold">
        /// The minimum matching percentage required for a translation memory segment to be applied (recommended to be 75% or higher). A value below 50 is treated as 50.<br/>
        /// Default Value: 75<br/>
        /// Example: 75
        /// </param>
        /// <param name="customInstructions">
        /// Specify a list of instructions to customize the translation behavior, as a JSON array of strings, for example `["Use a friendly, diplomatic tone"]`. Up to 10 custom instructions can be specified, each with a maximum of 300 characters.<br/>
        /// Rejected with `400` before the upload is accepted if the value is not a JSON array of strings or exceeds these limits.<br/>
        /// Example: ["Use a friendly, diplomatic tone"]
        /// </param>
        /// <param name="styleProfileId">
        /// Translate with a [style profile](/api-reference/style-profiles/list-all-style-profiles): its glossaries,<br/>
        /// style rule lists and translation memories through one ID. The profile is applied once the<br/>
        /// document's source language is known: the glossaries with a dictionary for the language pair, the<br/>
        /// style rule list for the target language, and the translation memories whose source language matches<br/>
        /// the document. A component that does not fit the language pair is left out; this is not an error.<br/>
        /// Cannot be combined with `glossary_id`, `glossary_ids`, `style_id`, `translation_memory_id`,<br/>
        /// `translation_memory_threshold` or `custom_instructions`. A request that combines them is rejected<br/>
        /// with `400 Bad Request`.<br/>
        /// A style profile that does not exist or that your account cannot access is not rejected at upload:<br/>
        /// the document status reports an error with the message `Style profile not found.`.<br/>
        /// Example: 3f1c9d0e-7a24-4b58-9c31-8f0e5d2a1b47
        /// </param>
        /// <param name="enableWatermark">
        /// When `true`, adds a "Translated by DeepL" watermark to the translated document.<br/>
        /// Only supported for `docx` and `pdf` output. For all other output formats the parameter is ignored and the document is returned without a watermark.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="enableQualityEvaluation">
        /// (beta) When `true`, DeepL also evaluates the finished translation and returns a `quality_evaluation_job_id`. Poll [`GET /v1/quality-evaluations/{job_id}`](/api-reference/quality-evaluations/poll) with it for a per-segment report of translation issues. The translation itself is unaffected.<br/>
        /// **Important:** Available to select customers; contact your customer success manager to enable it. Supported for `docx`, `pptx`, `pdf`, `srt`, `idml`, `xml`, `dita`, `mif`, and XLIFF 2.1 uploads, and for the [supported language pairs](/api-reference/quality-evaluations/poll#supported-language-pairs) only.<br/>
        /// Rejected before the upload is accepted: `403` if quality evaluation is not enabled for the account, `400` for an ineligible file type, an unsupported language pair, or a value other than `true` or `false`.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::DeepL.TranslateDocumentResponse> TranslateDocumentAsync(
            string targetLang,
            byte[] file,
            string? sourceLang = default,
            string? filename = default,
            string? outputFormat = default,
            string? inputConversionOptions = default,
            global::DeepL.Formality? formality = default,
            string? glossaryId = default,
            global::System.Collections.Generic.IList<string>? glossaryIds = default,
            string? styleId = default,
            global::System.Guid? translationMemoryId = default,
            int? translationMemoryThreshold = default,
            string? customInstructions = default,
            global::System.Guid? styleProfileId = default,
            bool? enableWatermark = default,
            bool? enableQualityEvaluation = default,
            global::DeepL.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Upload and Translate a Document<br/>
        /// Upload a document for translation and receive a `document_id` and `document_key`. Use<br/>
        /// them to poll the document status and download the translated file. Translation is<br/>
        /// asynchronous: the upload response confirms the request, not a finished translation.
        /// </summary>
        /// <param name="sourceLang">
        /// Language of the text to be translated. If this parameter is omitted, the API will attempt to<br/>
        /// detect the language of the text and translate it.<br/>
        /// For the full list of supported source languages, see [supported languages](https://developers.deepl.com/docs/getting-started/supported-languages) or query the [`GET /v3/languages` endpoint](https://developers.deepl.com/docs/languages/using-the-languages-api).<br/>
        /// Example: EN
        /// </param>
        /// <param name="targetLang">
        /// The language into which the text should be translated.<br/>
        /// For the full list of supported target languages, see [supported languages](https://developers.deepl.com/docs/getting-started/supported-languages) or query the [`GET /v3/languages` endpoint](https://developers.deepl.com/docs/languages/using-the-languages-api).<br/>
        /// Example: DE
        /// </param>
        /// <param name="file">
        /// The document file to be translated. The file name should be included in this part's content disposition. As an alternative, the filename parameter can be used. The following file types and extensions are supported:<br/>
        /// * `docx` - Microsoft Word Document<br/>
        /// * `pptx` - Microsoft PowerPoint Document<br/>
        /// * `xlsx` - Microsoft Excel Document<br/>
        /// * `xlsm` - Microsoft Excel Macro-Enabled Workbook<br/>
        /// * `pdf` - Portable Document Format<br/>
        /// * `htm / html` - HTML Document<br/>
        /// * `txt` - Plain Text Document<br/>
        /// * `xlf / xliff` - XLIFF Document (versions 1.2, 2.0, and 2.1)<br/>
        /// * `srt` - SRT Document<br/>
        /// * `vtt` - WebVTT Subtitle Document<br/>
        /// * `idml` - Adobe InDesign Markup Language<br/>
        /// * `xml` - XML Document<br/>
        /// * `json` - JSON Document<br/>
        /// * `yaml / yml` - YAML Document<br/>
        /// * `properties` - Java Properties Document<br/>
        /// * `strings` - iOS/macOS Strings Document<br/>
        /// * `md / markdown` - Markdown Document<br/>
        /// * `dita` - DITA topic (Darwin Information Typing Architecture)<br/>
        /// * `mif` - Adobe FrameMaker Interchange Format<br/>
        /// * `zip` - SCORM Package (e-learning content)<br/>
        /// * `odt` - OpenDocument Text Document<br/>
        /// * `rtf` - Rich Text Format Document<br/>
        /// * `resx` - .NET Resource Document<br/>
        /// * `jpeg` / `jpg` / `png` - Image
        /// </param>
        /// <param name="filename">
        /// The name of the uploaded file. Can be used as an alternative to including the file name in the file part's content disposition.
        /// </param>
        /// <param name="outputFormat">
        /// File extension of desired format of translated file, for example: `docx`. If unspecified, by default the translated file will be in the same format as the input file.
        /// </param>
        /// <param name="inputConversionOptions">
        /// Comma-separated list of `key:value` conversion options, prefixed with a version, that control how the input document is converted before translation. For example: `version:1,suppress-image-types:all`.<br/>
        /// Supported keys:<br/>
        /// * `suppress-image-types` - Leaves the specified types of images embedded in the document untranslated. The value is a hyphen-separated list of image content types (for example `logo-photo` suppresses logos and photos), or `all` to suppress every embedded image. Recognized image content types: `logo`, `icon`, `decorative`, `barcode`, `formula`, `signature`, `handwriting`, `stamp`, `screenshot`, `diagram`, `chart`, `photo`, `illustration`, `comic`, `music`, `infographic`, `table`, `text`, `other`, `unknown`. Only `pptx` documents support this key.<br/>
        /// * `json-placeholders` - Controls how brace-delimited placeholders in `json` string values are handled. `protect` (the default) keeps identifier-shaped placeholders such as `{stars}` or `{{userName}}` verbatim so they are not translated; `translate` translates them along with the surrounding text. ICU MessageFormat skeletons such as `{count, plural, one {# item} other {# items}}` are always protected, with only the branch text translated, in both modes. Multi-word groups such as `{see note}` are treated as translatable text in both modes.<br/>
        /// For other file types this parameter is ignored. Unrecognized keys are ignored.<br/>
        /// Example: version:1,suppress-image-types:all
        /// </param>
        /// <param name="formality">
        /// Sets whether the translated text should lean towards formal or informal language.<br/>
        /// This feature is only available for certain target languages. Setting this parameter<br/>
        /// with a target language that does not support formality will fail, unless one of the<br/>
        /// `prefer_...` options are used.<br/>
        /// Possible options are:<br/>
        /// * `default` (default)<br/>
        /// * `more` - for a more formal language<br/>
        /// * `less` - for a more informal language<br/>
        /// * `prefer_more` - for a more formal language if available, otherwise fallback to default formality<br/>
        /// * `prefer_less` - for a more informal language if available, otherwise fallback to default formality<br/>
        /// Default Value: default<br/>
        /// Example: prefer_more
        /// </param>
        /// <param name="glossaryId">
        /// A unique ID assigned to a glossary. To check glossary support for a language pair, call `GET /v3/languages?resource=translate_document` and verify the `glossary` feature key is present on both the source and target language.<br/>
        /// Requires the `source_lang` parameter. The request returns a `400` if `source_lang` is omitted.<br/>
        /// Cannot be used together with `glossary_ids`.<br/>
        /// Example: def3a26b-3e84-45b3-84ae-0c0aaf3525f7
        /// </param>
        /// <param name="glossaryIds">
        /// Comma-separated list of up to 5 glossary IDs to use for the translation. Each glossary's matching terms are applied to the translated document. May also be sent as a repeated parameter.<br/>
        /// Every listed glossary must contain a dictionary for the requested language pair.<br/>
        /// Requires the `source_lang` parameter. The request returns a `400` if `source_lang` is omitted.<br/>
        /// Cannot be used together with `glossary_id`.
        /// </param>
        /// <param name="styleId">
        /// Specify the [style rule list](/docs/customize/using-style-rules) to use for the translation.<br/>
        /// **Important:** The target language has to match the language of the style rule list. A list<br/>
        /// created for a root language (for example `en`) applies to that language and all of its variants<br/>
        /// (`EN-GB`, `EN-US`). A list created for a variant (for example `en-GB`) applies only when<br/>
        /// `target_lang` is that variant.<br/>
        /// Example: 7ff9bfd6-cd85-4190-8503-d6215a321519
        /// </param>
        /// <param name="translationMemoryId">
        /// A unique ID assigned to a translation memory.<br/>
        /// Example: a74d88fb-ed2a-4943-a664-a4512398b994
        /// </param>
        /// <param name="translationMemoryThreshold">
        /// The minimum matching percentage required for a translation memory segment to be applied (recommended to be 75% or higher). A value below 50 is treated as 50.<br/>
        /// Default Value: 75<br/>
        /// Example: 75
        /// </param>
        /// <param name="customInstructions">
        /// Specify a list of instructions to customize the translation behavior, as a JSON array of strings, for example `["Use a friendly, diplomatic tone"]`. Up to 10 custom instructions can be specified, each with a maximum of 300 characters.<br/>
        /// Rejected with `400` before the upload is accepted if the value is not a JSON array of strings or exceeds these limits.<br/>
        /// Example: ["Use a friendly, diplomatic tone"]
        /// </param>
        /// <param name="styleProfileId">
        /// Translate with a [style profile](/api-reference/style-profiles/list-all-style-profiles): its glossaries,<br/>
        /// style rule lists and translation memories through one ID. The profile is applied once the<br/>
        /// document's source language is known: the glossaries with a dictionary for the language pair, the<br/>
        /// style rule list for the target language, and the translation memories whose source language matches<br/>
        /// the document. A component that does not fit the language pair is left out; this is not an error.<br/>
        /// Cannot be combined with `glossary_id`, `glossary_ids`, `style_id`, `translation_memory_id`,<br/>
        /// `translation_memory_threshold` or `custom_instructions`. A request that combines them is rejected<br/>
        /// with `400 Bad Request`.<br/>
        /// A style profile that does not exist or that your account cannot access is not rejected at upload:<br/>
        /// the document status reports an error with the message `Style profile not found.`.<br/>
        /// Example: 3f1c9d0e-7a24-4b58-9c31-8f0e5d2a1b47
        /// </param>
        /// <param name="enableWatermark">
        /// When `true`, adds a "Translated by DeepL" watermark to the translated document.<br/>
        /// Only supported for `docx` and `pdf` output. For all other output formats the parameter is ignored and the document is returned without a watermark.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="enableQualityEvaluation">
        /// (beta) When `true`, DeepL also evaluates the finished translation and returns a `quality_evaluation_job_id`. Poll [`GET /v1/quality-evaluations/{job_id}`](/api-reference/quality-evaluations/poll) with it for a per-segment report of translation issues. The translation itself is unaffected.<br/>
        /// **Important:** Available to select customers; contact your customer success manager to enable it. Supported for `docx`, `pptx`, `pdf`, `srt`, `idml`, `xml`, `dita`, `mif`, and XLIFF 2.1 uploads, and for the [supported language pairs](/api-reference/quality-evaluations/poll#supported-language-pairs) only.<br/>
        /// Rejected before the upload is accepted: `403` if quality evaluation is not enabled for the account, `400` for an ineligible file type, an unsupported language pair, or a value other than `true` or `false`.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::DeepL.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::DeepL.TranslateDocumentResponse> TranslateDocumentAsync(
            string targetLang,
            global::System.IO.Stream file,
            string? sourceLang = default,
            string? filename = default,
            string? outputFormat = default,
            string? inputConversionOptions = default,
            global::DeepL.Formality? formality = default,
            string? glossaryId = default,
            global::System.Collections.Generic.IList<string>? glossaryIds = default,
            string? styleId = default,
            global::System.Guid? translationMemoryId = default,
            int? translationMemoryThreshold = default,
            string? customInstructions = default,
            global::System.Guid? styleProfileId = default,
            bool? enableWatermark = default,
            bool? enableQualityEvaluation = default,
            global::DeepL.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Upload and Translate a Document<br/>
        /// Upload a document for translation and receive a `document_id` and `document_key`. Use<br/>
        /// them to poll the document status and download the translated file. Translation is<br/>
        /// asynchronous: the upload response confirms the request, not a finished translation.
        /// </summary>
        /// <param name="sourceLang">
        /// Language of the text to be translated. If this parameter is omitted, the API will attempt to<br/>
        /// detect the language of the text and translate it.<br/>
        /// For the full list of supported source languages, see [supported languages](https://developers.deepl.com/docs/getting-started/supported-languages) or query the [`GET /v3/languages` endpoint](https://developers.deepl.com/docs/languages/using-the-languages-api).<br/>
        /// Example: EN
        /// </param>
        /// <param name="targetLang">
        /// The language into which the text should be translated.<br/>
        /// For the full list of supported target languages, see [supported languages](https://developers.deepl.com/docs/getting-started/supported-languages) or query the [`GET /v3/languages` endpoint](https://developers.deepl.com/docs/languages/using-the-languages-api).<br/>
        /// Example: DE
        /// </param>
        /// <param name="file">
        /// The document file to be translated. The file name should be included in this part's content disposition. As an alternative, the filename parameter can be used. The following file types and extensions are supported:<br/>
        /// * `docx` - Microsoft Word Document<br/>
        /// * `pptx` - Microsoft PowerPoint Document<br/>
        /// * `xlsx` - Microsoft Excel Document<br/>
        /// * `xlsm` - Microsoft Excel Macro-Enabled Workbook<br/>
        /// * `pdf` - Portable Document Format<br/>
        /// * `htm / html` - HTML Document<br/>
        /// * `txt` - Plain Text Document<br/>
        /// * `xlf / xliff` - XLIFF Document (versions 1.2, 2.0, and 2.1)<br/>
        /// * `srt` - SRT Document<br/>
        /// * `vtt` - WebVTT Subtitle Document<br/>
        /// * `idml` - Adobe InDesign Markup Language<br/>
        /// * `xml` - XML Document<br/>
        /// * `json` - JSON Document<br/>
        /// * `yaml / yml` - YAML Document<br/>
        /// * `properties` - Java Properties Document<br/>
        /// * `strings` - iOS/macOS Strings Document<br/>
        /// * `md / markdown` - Markdown Document<br/>
        /// * `dita` - DITA topic (Darwin Information Typing Architecture)<br/>
        /// * `mif` - Adobe FrameMaker Interchange Format<br/>
        /// * `zip` - SCORM Package (e-learning content)<br/>
        /// * `odt` - OpenDocument Text Document<br/>
        /// * `rtf` - Rich Text Format Document<br/>
        /// * `resx` - .NET Resource Document<br/>
        /// * `jpeg` / `jpg` / `png` - Image
        /// </param>
        /// <param name="filename">
        /// The name of the uploaded file. Can be used as an alternative to including the file name in the file part's content disposition.
        /// </param>
        /// <param name="outputFormat">
        /// File extension of desired format of translated file, for example: `docx`. If unspecified, by default the translated file will be in the same format as the input file.
        /// </param>
        /// <param name="inputConversionOptions">
        /// Comma-separated list of `key:value` conversion options, prefixed with a version, that control how the input document is converted before translation. For example: `version:1,suppress-image-types:all`.<br/>
        /// Supported keys:<br/>
        /// * `suppress-image-types` - Leaves the specified types of images embedded in the document untranslated. The value is a hyphen-separated list of image content types (for example `logo-photo` suppresses logos and photos), or `all` to suppress every embedded image. Recognized image content types: `logo`, `icon`, `decorative`, `barcode`, `formula`, `signature`, `handwriting`, `stamp`, `screenshot`, `diagram`, `chart`, `photo`, `illustration`, `comic`, `music`, `infographic`, `table`, `text`, `other`, `unknown`. Only `pptx` documents support this key.<br/>
        /// * `json-placeholders` - Controls how brace-delimited placeholders in `json` string values are handled. `protect` (the default) keeps identifier-shaped placeholders such as `{stars}` or `{{userName}}` verbatim so they are not translated; `translate` translates them along with the surrounding text. ICU MessageFormat skeletons such as `{count, plural, one {# item} other {# items}}` are always protected, with only the branch text translated, in both modes. Multi-word groups such as `{see note}` are treated as translatable text in both modes.<br/>
        /// For other file types this parameter is ignored. Unrecognized keys are ignored.<br/>
        /// Example: version:1,suppress-image-types:all
        /// </param>
        /// <param name="formality">
        /// Sets whether the translated text should lean towards formal or informal language.<br/>
        /// This feature is only available for certain target languages. Setting this parameter<br/>
        /// with a target language that does not support formality will fail, unless one of the<br/>
        /// `prefer_...` options are used.<br/>
        /// Possible options are:<br/>
        /// * `default` (default)<br/>
        /// * `more` - for a more formal language<br/>
        /// * `less` - for a more informal language<br/>
        /// * `prefer_more` - for a more formal language if available, otherwise fallback to default formality<br/>
        /// * `prefer_less` - for a more informal language if available, otherwise fallback to default formality<br/>
        /// Default Value: default<br/>
        /// Example: prefer_more
        /// </param>
        /// <param name="glossaryId">
        /// A unique ID assigned to a glossary. To check glossary support for a language pair, call `GET /v3/languages?resource=translate_document` and verify the `glossary` feature key is present on both the source and target language.<br/>
        /// Requires the `source_lang` parameter. The request returns a `400` if `source_lang` is omitted.<br/>
        /// Cannot be used together with `glossary_ids`.<br/>
        /// Example: def3a26b-3e84-45b3-84ae-0c0aaf3525f7
        /// </param>
        /// <param name="glossaryIds">
        /// Comma-separated list of up to 5 glossary IDs to use for the translation. Each glossary's matching terms are applied to the translated document. May also be sent as a repeated parameter.<br/>
        /// Every listed glossary must contain a dictionary for the requested language pair.<br/>
        /// Requires the `source_lang` parameter. The request returns a `400` if `source_lang` is omitted.<br/>
        /// Cannot be used together with `glossary_id`.
        /// </param>
        /// <param name="styleId">
        /// Specify the [style rule list](/docs/customize/using-style-rules) to use for the translation.<br/>
        /// **Important:** The target language has to match the language of the style rule list. A list<br/>
        /// created for a root language (for example `en`) applies to that language and all of its variants<br/>
        /// (`EN-GB`, `EN-US`). A list created for a variant (for example `en-GB`) applies only when<br/>
        /// `target_lang` is that variant.<br/>
        /// Example: 7ff9bfd6-cd85-4190-8503-d6215a321519
        /// </param>
        /// <param name="translationMemoryId">
        /// A unique ID assigned to a translation memory.<br/>
        /// Example: a74d88fb-ed2a-4943-a664-a4512398b994
        /// </param>
        /// <param name="translationMemoryThreshold">
        /// The minimum matching percentage required for a translation memory segment to be applied (recommended to be 75% or higher). A value below 50 is treated as 50.<br/>
        /// Default Value: 75<br/>
        /// Example: 75
        /// </param>
        /// <param name="customInstructions">
        /// Specify a list of instructions to customize the translation behavior, as a JSON array of strings, for example `["Use a friendly, diplomatic tone"]`. Up to 10 custom instructions can be specified, each with a maximum of 300 characters.<br/>
        /// Rejected with `400` before the upload is accepted if the value is not a JSON array of strings or exceeds these limits.<br/>
        /// Example: ["Use a friendly, diplomatic tone"]
        /// </param>
        /// <param name="styleProfileId">
        /// Translate with a [style profile](/api-reference/style-profiles/list-all-style-profiles): its glossaries,<br/>
        /// style rule lists and translation memories through one ID. The profile is applied once the<br/>
        /// document's source language is known: the glossaries with a dictionary for the language pair, the<br/>
        /// style rule list for the target language, and the translation memories whose source language matches<br/>
        /// the document. A component that does not fit the language pair is left out; this is not an error.<br/>
        /// Cannot be combined with `glossary_id`, `glossary_ids`, `style_id`, `translation_memory_id`,<br/>
        /// `translation_memory_threshold` or `custom_instructions`. A request that combines them is rejected<br/>
        /// with `400 Bad Request`.<br/>
        /// A style profile that does not exist or that your account cannot access is not rejected at upload:<br/>
        /// the document status reports an error with the message `Style profile not found.`.<br/>
        /// Example: 3f1c9d0e-7a24-4b58-9c31-8f0e5d2a1b47
        /// </param>
        /// <param name="enableWatermark">
        /// When `true`, adds a "Translated by DeepL" watermark to the translated document.<br/>
        /// Only supported for `docx` and `pdf` output. For all other output formats the parameter is ignored and the document is returned without a watermark.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="enableQualityEvaluation">
        /// (beta) When `true`, DeepL also evaluates the finished translation and returns a `quality_evaluation_job_id`. Poll [`GET /v1/quality-evaluations/{job_id}`](/api-reference/quality-evaluations/poll) with it for a per-segment report of translation issues. The translation itself is unaffected.<br/>
        /// **Important:** Available to select customers; contact your customer success manager to enable it. Supported for `docx`, `pptx`, `pdf`, `srt`, `idml`, `xml`, `dita`, `mif`, and XLIFF 2.1 uploads, and for the [supported language pairs](/api-reference/quality-evaluations/poll#supported-language-pairs) only.<br/>
        /// Rejected before the upload is accepted: `403` if quality evaluation is not enabled for the account, `400` for an ineligible file type, an unsupported language pair, or a value other than `true` or `false`.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::DeepL.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::DeepL.AutoSDKHttpResponse<global::DeepL.TranslateDocumentResponse>> TranslateDocumentAsResponseAsync(
            string targetLang,
            global::System.IO.Stream file,
            string? sourceLang = default,
            string? filename = default,
            string? outputFormat = default,
            string? inputConversionOptions = default,
            global::DeepL.Formality? formality = default,
            string? glossaryId = default,
            global::System.Collections.Generic.IList<string>? glossaryIds = default,
            string? styleId = default,
            global::System.Guid? translationMemoryId = default,
            int? translationMemoryThreshold = default,
            string? customInstructions = default,
            global::System.Guid? styleProfileId = default,
            bool? enableWatermark = default,
            bool? enableQualityEvaluation = default,
            global::DeepL.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Upload and Translate a Document<br/>
        /// Upload a document for translation and receive a `document_id` and `document_key`. Use<br/>
        /// them to poll the document status and download the translated file. Translation is<br/>
        /// asynchronous: the upload response confirms the request, not a finished translation.
        /// </summary>
        /// <param name="sourceLang">
        /// Language of the text to be translated. If this parameter is omitted, the API will attempt to<br/>
        /// detect the language of the text and translate it.<br/>
        /// For the full list of supported source languages, see [supported languages](https://developers.deepl.com/docs/getting-started/supported-languages) or query the [`GET /v3/languages` endpoint](https://developers.deepl.com/docs/languages/using-the-languages-api).<br/>
        /// Example: EN
        /// </param>
        /// <param name="targetLang">
        /// The language into which the text should be translated.<br/>
        /// For the full list of supported target languages, see [supported languages](https://developers.deepl.com/docs/getting-started/supported-languages) or query the [`GET /v3/languages` endpoint](https://developers.deepl.com/docs/languages/using-the-languages-api).<br/>
        /// Example: DE
        /// </param>
        /// <param name="file">
        /// The memory to send as the multipart 'file' file part without copying it into an array. Keep it valid and unmodified until the call completes, including retries; it is resent as-is on each attempt and never retained.
        /// </param>
        /// <param name="filename">
        /// The name of the uploaded file. Can be used as an alternative to including the file name in the file part's content disposition.
        /// </param>
        /// <param name="outputFormat">
        /// File extension of desired format of translated file, for example: `docx`. If unspecified, by default the translated file will be in the same format as the input file.
        /// </param>
        /// <param name="inputConversionOptions">
        /// Comma-separated list of `key:value` conversion options, prefixed with a version, that control how the input document is converted before translation. For example: `version:1,suppress-image-types:all`.<br/>
        /// Supported keys:<br/>
        /// * `suppress-image-types` - Leaves the specified types of images embedded in the document untranslated. The value is a hyphen-separated list of image content types (for example `logo-photo` suppresses logos and photos), or `all` to suppress every embedded image. Recognized image content types: `logo`, `icon`, `decorative`, `barcode`, `formula`, `signature`, `handwriting`, `stamp`, `screenshot`, `diagram`, `chart`, `photo`, `illustration`, `comic`, `music`, `infographic`, `table`, `text`, `other`, `unknown`. Only `pptx` documents support this key.<br/>
        /// * `json-placeholders` - Controls how brace-delimited placeholders in `json` string values are handled. `protect` (the default) keeps identifier-shaped placeholders such as `{stars}` or `{{userName}}` verbatim so they are not translated; `translate` translates them along with the surrounding text. ICU MessageFormat skeletons such as `{count, plural, one {# item} other {# items}}` are always protected, with only the branch text translated, in both modes. Multi-word groups such as `{see note}` are treated as translatable text in both modes.<br/>
        /// For other file types this parameter is ignored. Unrecognized keys are ignored.<br/>
        /// Example: version:1,suppress-image-types:all
        /// </param>
        /// <param name="formality">
        /// Sets whether the translated text should lean towards formal or informal language.<br/>
        /// This feature is only available for certain target languages. Setting this parameter<br/>
        /// with a target language that does not support formality will fail, unless one of the<br/>
        /// `prefer_...` options are used.<br/>
        /// Possible options are:<br/>
        /// * `default` (default)<br/>
        /// * `more` - for a more formal language<br/>
        /// * `less` - for a more informal language<br/>
        /// * `prefer_more` - for a more formal language if available, otherwise fallback to default formality<br/>
        /// * `prefer_less` - for a more informal language if available, otherwise fallback to default formality<br/>
        /// Default Value: default<br/>
        /// Example: prefer_more
        /// </param>
        /// <param name="glossaryId">
        /// A unique ID assigned to a glossary. To check glossary support for a language pair, call `GET /v3/languages?resource=translate_document` and verify the `glossary` feature key is present on both the source and target language.<br/>
        /// Requires the `source_lang` parameter. The request returns a `400` if `source_lang` is omitted.<br/>
        /// Cannot be used together with `glossary_ids`.<br/>
        /// Example: def3a26b-3e84-45b3-84ae-0c0aaf3525f7
        /// </param>
        /// <param name="glossaryIds">
        /// Comma-separated list of up to 5 glossary IDs to use for the translation. Each glossary's matching terms are applied to the translated document. May also be sent as a repeated parameter.<br/>
        /// Every listed glossary must contain a dictionary for the requested language pair.<br/>
        /// Requires the `source_lang` parameter. The request returns a `400` if `source_lang` is omitted.<br/>
        /// Cannot be used together with `glossary_id`.
        /// </param>
        /// <param name="styleId">
        /// Specify the [style rule list](/docs/customize/using-style-rules) to use for the translation.<br/>
        /// **Important:** The target language has to match the language of the style rule list. A list<br/>
        /// created for a root language (for example `en`) applies to that language and all of its variants<br/>
        /// (`EN-GB`, `EN-US`). A list created for a variant (for example `en-GB`) applies only when<br/>
        /// `target_lang` is that variant.<br/>
        /// Example: 7ff9bfd6-cd85-4190-8503-d6215a321519
        /// </param>
        /// <param name="translationMemoryId">
        /// A unique ID assigned to a translation memory.<br/>
        /// Example: a74d88fb-ed2a-4943-a664-a4512398b994
        /// </param>
        /// <param name="translationMemoryThreshold">
        /// The minimum matching percentage required for a translation memory segment to be applied (recommended to be 75% or higher). A value below 50 is treated as 50.<br/>
        /// Default Value: 75<br/>
        /// Example: 75
        /// </param>
        /// <param name="customInstructions">
        /// Specify a list of instructions to customize the translation behavior, as a JSON array of strings, for example `["Use a friendly, diplomatic tone"]`. Up to 10 custom instructions can be specified, each with a maximum of 300 characters.<br/>
        /// Rejected with `400` before the upload is accepted if the value is not a JSON array of strings or exceeds these limits.<br/>
        /// Example: ["Use a friendly, diplomatic tone"]
        /// </param>
        /// <param name="styleProfileId">
        /// Translate with a [style profile](/api-reference/style-profiles/list-all-style-profiles): its glossaries,<br/>
        /// style rule lists and translation memories through one ID. The profile is applied once the<br/>
        /// document's source language is known: the glossaries with a dictionary for the language pair, the<br/>
        /// style rule list for the target language, and the translation memories whose source language matches<br/>
        /// the document. A component that does not fit the language pair is left out; this is not an error.<br/>
        /// Cannot be combined with `glossary_id`, `glossary_ids`, `style_id`, `translation_memory_id`,<br/>
        /// `translation_memory_threshold` or `custom_instructions`. A request that combines them is rejected<br/>
        /// with `400 Bad Request`.<br/>
        /// A style profile that does not exist or that your account cannot access is not rejected at upload:<br/>
        /// the document status reports an error with the message `Style profile not found.`.<br/>
        /// Example: 3f1c9d0e-7a24-4b58-9c31-8f0e5d2a1b47
        /// </param>
        /// <param name="enableWatermark">
        /// When `true`, adds a "Translated by DeepL" watermark to the translated document.<br/>
        /// Only supported for `docx` and `pdf` output. For all other output formats the parameter is ignored and the document is returned without a watermark.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="enableQualityEvaluation">
        /// (beta) When `true`, DeepL also evaluates the finished translation and returns a `quality_evaluation_job_id`. Poll [`GET /v1/quality-evaluations/{job_id}`](/api-reference/quality-evaluations/poll) with it for a per-segment report of translation issues. The translation itself is unaffected.<br/>
        /// **Important:** Available to select customers; contact your customer success manager to enable it. Supported for `docx`, `pptx`, `pdf`, `srt`, `idml`, `xml`, `dita`, `mif`, and XLIFF 2.1 uploads, and for the [supported language pairs](/api-reference/quality-evaluations/poll#supported-language-pairs) only.<br/>
        /// Rejected before the upload is accepted: `403` if quality evaluation is not enabled for the account, `400` for an ineligible file type, an unsupported language pair, or a value other than `true` or `false`.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::DeepL.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::DeepL.TranslateDocumentResponse> TranslateDocumentAsync(
            string targetLang,
            global::System.ReadOnlyMemory<byte> file,
            string? sourceLang = default,
            string? filename = default,
            string? outputFormat = default,
            string? inputConversionOptions = default,
            global::DeepL.Formality? formality = default,
            string? glossaryId = default,
            global::System.Collections.Generic.IList<string>? glossaryIds = default,
            string? styleId = default,
            global::System.Guid? translationMemoryId = default,
            int? translationMemoryThreshold = default,
            string? customInstructions = default,
            global::System.Guid? styleProfileId = default,
            bool? enableWatermark = default,
            bool? enableQualityEvaluation = default,
            global::DeepL.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Upload and Translate a Document<br/>
        /// Upload a document for translation and receive a `document_id` and `document_key`. Use<br/>
        /// them to poll the document status and download the translated file. Translation is<br/>
        /// asynchronous: the upload response confirms the request, not a finished translation.
        /// </summary>
        /// <param name="sourceLang">
        /// Language of the text to be translated. If this parameter is omitted, the API will attempt to<br/>
        /// detect the language of the text and translate it.<br/>
        /// For the full list of supported source languages, see [supported languages](https://developers.deepl.com/docs/getting-started/supported-languages) or query the [`GET /v3/languages` endpoint](https://developers.deepl.com/docs/languages/using-the-languages-api).<br/>
        /// Example: EN
        /// </param>
        /// <param name="targetLang">
        /// The language into which the text should be translated.<br/>
        /// For the full list of supported target languages, see [supported languages](https://developers.deepl.com/docs/getting-started/supported-languages) or query the [`GET /v3/languages` endpoint](https://developers.deepl.com/docs/languages/using-the-languages-api).<br/>
        /// Example: DE
        /// </param>
        /// <param name="file">
        /// The sequence to send as the multipart 'file' file part without copying it into an array. Keep it valid and unmodified until the call completes, including retries; it is resent as-is on each attempt and never retained.
        /// </param>
        /// <param name="filename">
        /// The name of the uploaded file. Can be used as an alternative to including the file name in the file part's content disposition.
        /// </param>
        /// <param name="outputFormat">
        /// File extension of desired format of translated file, for example: `docx`. If unspecified, by default the translated file will be in the same format as the input file.
        /// </param>
        /// <param name="inputConversionOptions">
        /// Comma-separated list of `key:value` conversion options, prefixed with a version, that control how the input document is converted before translation. For example: `version:1,suppress-image-types:all`.<br/>
        /// Supported keys:<br/>
        /// * `suppress-image-types` - Leaves the specified types of images embedded in the document untranslated. The value is a hyphen-separated list of image content types (for example `logo-photo` suppresses logos and photos), or `all` to suppress every embedded image. Recognized image content types: `logo`, `icon`, `decorative`, `barcode`, `formula`, `signature`, `handwriting`, `stamp`, `screenshot`, `diagram`, `chart`, `photo`, `illustration`, `comic`, `music`, `infographic`, `table`, `text`, `other`, `unknown`. Only `pptx` documents support this key.<br/>
        /// * `json-placeholders` - Controls how brace-delimited placeholders in `json` string values are handled. `protect` (the default) keeps identifier-shaped placeholders such as `{stars}` or `{{userName}}` verbatim so they are not translated; `translate` translates them along with the surrounding text. ICU MessageFormat skeletons such as `{count, plural, one {# item} other {# items}}` are always protected, with only the branch text translated, in both modes. Multi-word groups such as `{see note}` are treated as translatable text in both modes.<br/>
        /// For other file types this parameter is ignored. Unrecognized keys are ignored.<br/>
        /// Example: version:1,suppress-image-types:all
        /// </param>
        /// <param name="formality">
        /// Sets whether the translated text should lean towards formal or informal language.<br/>
        /// This feature is only available for certain target languages. Setting this parameter<br/>
        /// with a target language that does not support formality will fail, unless one of the<br/>
        /// `prefer_...` options are used.<br/>
        /// Possible options are:<br/>
        /// * `default` (default)<br/>
        /// * `more` - for a more formal language<br/>
        /// * `less` - for a more informal language<br/>
        /// * `prefer_more` - for a more formal language if available, otherwise fallback to default formality<br/>
        /// * `prefer_less` - for a more informal language if available, otherwise fallback to default formality<br/>
        /// Default Value: default<br/>
        /// Example: prefer_more
        /// </param>
        /// <param name="glossaryId">
        /// A unique ID assigned to a glossary. To check glossary support for a language pair, call `GET /v3/languages?resource=translate_document` and verify the `glossary` feature key is present on both the source and target language.<br/>
        /// Requires the `source_lang` parameter. The request returns a `400` if `source_lang` is omitted.<br/>
        /// Cannot be used together with `glossary_ids`.<br/>
        /// Example: def3a26b-3e84-45b3-84ae-0c0aaf3525f7
        /// </param>
        /// <param name="glossaryIds">
        /// Comma-separated list of up to 5 glossary IDs to use for the translation. Each glossary's matching terms are applied to the translated document. May also be sent as a repeated parameter.<br/>
        /// Every listed glossary must contain a dictionary for the requested language pair.<br/>
        /// Requires the `source_lang` parameter. The request returns a `400` if `source_lang` is omitted.<br/>
        /// Cannot be used together with `glossary_id`.
        /// </param>
        /// <param name="styleId">
        /// Specify the [style rule list](/docs/customize/using-style-rules) to use for the translation.<br/>
        /// **Important:** The target language has to match the language of the style rule list. A list<br/>
        /// created for a root language (for example `en`) applies to that language and all of its variants<br/>
        /// (`EN-GB`, `EN-US`). A list created for a variant (for example `en-GB`) applies only when<br/>
        /// `target_lang` is that variant.<br/>
        /// Example: 7ff9bfd6-cd85-4190-8503-d6215a321519
        /// </param>
        /// <param name="translationMemoryId">
        /// A unique ID assigned to a translation memory.<br/>
        /// Example: a74d88fb-ed2a-4943-a664-a4512398b994
        /// </param>
        /// <param name="translationMemoryThreshold">
        /// The minimum matching percentage required for a translation memory segment to be applied (recommended to be 75% or higher). A value below 50 is treated as 50.<br/>
        /// Default Value: 75<br/>
        /// Example: 75
        /// </param>
        /// <param name="customInstructions">
        /// Specify a list of instructions to customize the translation behavior, as a JSON array of strings, for example `["Use a friendly, diplomatic tone"]`. Up to 10 custom instructions can be specified, each with a maximum of 300 characters.<br/>
        /// Rejected with `400` before the upload is accepted if the value is not a JSON array of strings or exceeds these limits.<br/>
        /// Example: ["Use a friendly, diplomatic tone"]
        /// </param>
        /// <param name="styleProfileId">
        /// Translate with a [style profile](/api-reference/style-profiles/list-all-style-profiles): its glossaries,<br/>
        /// style rule lists and translation memories through one ID. The profile is applied once the<br/>
        /// document's source language is known: the glossaries with a dictionary for the language pair, the<br/>
        /// style rule list for the target language, and the translation memories whose source language matches<br/>
        /// the document. A component that does not fit the language pair is left out; this is not an error.<br/>
        /// Cannot be combined with `glossary_id`, `glossary_ids`, `style_id`, `translation_memory_id`,<br/>
        /// `translation_memory_threshold` or `custom_instructions`. A request that combines them is rejected<br/>
        /// with `400 Bad Request`.<br/>
        /// A style profile that does not exist or that your account cannot access is not rejected at upload:<br/>
        /// the document status reports an error with the message `Style profile not found.`.<br/>
        /// Example: 3f1c9d0e-7a24-4b58-9c31-8f0e5d2a1b47
        /// </param>
        /// <param name="enableWatermark">
        /// When `true`, adds a "Translated by DeepL" watermark to the translated document.<br/>
        /// Only supported for `docx` and `pdf` output. For all other output formats the parameter is ignored and the document is returned without a watermark.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="enableQualityEvaluation">
        /// (beta) When `true`, DeepL also evaluates the finished translation and returns a `quality_evaluation_job_id`. Poll [`GET /v1/quality-evaluations/{job_id}`](/api-reference/quality-evaluations/poll) with it for a per-segment report of translation issues. The translation itself is unaffected.<br/>
        /// **Important:** Available to select customers; contact your customer success manager to enable it. Supported for `docx`, `pptx`, `pdf`, `srt`, `idml`, `xml`, `dita`, `mif`, and XLIFF 2.1 uploads, and for the [supported language pairs](/api-reference/quality-evaluations/poll#supported-language-pairs) only.<br/>
        /// Rejected before the upload is accepted: `403` if quality evaluation is not enabled for the account, `400` for an ineligible file type, an unsupported language pair, or a value other than `true` or `false`.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::DeepL.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::DeepL.TranslateDocumentResponse> TranslateDocumentAsync(
            string targetLang,
            global::System.Buffers.ReadOnlySequence<byte> file,
            string? sourceLang = default,
            string? filename = default,
            string? outputFormat = default,
            string? inputConversionOptions = default,
            global::DeepL.Formality? formality = default,
            string? glossaryId = default,
            global::System.Collections.Generic.IList<string>? glossaryIds = default,
            string? styleId = default,
            global::System.Guid? translationMemoryId = default,
            int? translationMemoryThreshold = default,
            string? customInstructions = default,
            global::System.Guid? styleProfileId = default,
            bool? enableWatermark = default,
            bool? enableQualityEvaluation = default,
            global::DeepL.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}