
#nullable enable

namespace Soniox
{
    public partial class InteractionsClient
    {


        private static readonly global::Soniox.EndPointSecurityRequirement s_CreateInteractionSecurityRequirement0 =
            new global::Soniox.EndPointSecurityRequirement
            {
                Authorizations = new global::Soniox.EndPointAuthorizationRequirement[]
                {                    new global::Soniox.EndPointAuthorizationRequirement
                    {
                        Type = "Http",
                        SchemeId = "HttpBearer",
                        Location = "Header",
                        Name = "Bearer",
                        FriendlyName = "Bearer",
                    },
                },
            };
        private static readonly global::Soniox.EndPointSecurityRequirement[] s_CreateInteractionSecurityRequirements =
            new global::Soniox.EndPointSecurityRequirement[]
            {                s_CreateInteractionSecurityRequirement0,
            };
        partial void PrepareCreateInteractionArguments(
            global::System.Net.Http.HttpClient httpClient,
            global::Soniox.CreateInteractionPayload request);
        partial void PrepareCreateInteractionRequest(
            global::System.Net.Http.HttpClient httpClient,
            global::System.Net.Http.HttpRequestMessage httpRequestMessage,
            global::Soniox.CreateInteractionPayload request);
        partial void ProcessCreateInteractionResponse(
            global::System.Net.Http.HttpClient httpClient,
            global::System.Net.Http.HttpResponseMessage httpResponseMessage);

        partial void ProcessCreateInteractionResponseContent(
            global::System.Net.Http.HttpClient httpClient,
            global::System.Net.Http.HttpResponseMessage httpResponseMessage,
            ref string content);

        /// <summary>
        /// Create interaction<br/>
        /// Clients can use this endpoint to create an interaction for a client to connect to. The server returns the WebSocket URL of the interaction and a single-use temporary API key. A backend service can pass both to a client that must not hold the Soniox Project API key, such as a browser. The client must connect before `expires_at`. Otherwise the server ends the interaction with the end reason `never_connected`.<br/>
        /// A backend service can also create an interaction and connect to it in one step: the backend service opens the WebSocket with its Soniox Project API key, and sends a `create` message. See [WebSocket API](https://docs.soniox.com/api-reference/interactions/websocket-api).
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Soniox.ApiException"></exception>
        public async global::System.Threading.Tasks.Task<global::Soniox.CreateInteractionResponse> CreateInteractionAsync(

            global::Soniox.CreateInteractionPayload request,
            global::Soniox.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default)
        {
            var __response = await CreateInteractionAsResponseAsync(

                request: request,
                requestOptions: requestOptions,
                cancellationToken: cancellationToken
            ).ConfigureAwait(false);

            return __response.Body;
        }
        /// <summary>
        /// Create interaction<br/>
        /// Clients can use this endpoint to create an interaction for a client to connect to. The server returns the WebSocket URL of the interaction and a single-use temporary API key. A backend service can pass both to a client that must not hold the Soniox Project API key, such as a browser. The client must connect before `expires_at`. Otherwise the server ends the interaction with the end reason `never_connected`.<br/>
        /// A backend service can also create an interaction and connect to it in one step: the backend service opens the WebSocket with its Soniox Project API key, and sends a `create` message. See [WebSocket API](https://docs.soniox.com/api-reference/interactions/websocket-api).
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Soniox.ApiException"></exception>
        public async global::System.Threading.Tasks.Task<global::Soniox.AutoSDKHttpResponse<global::Soniox.CreateInteractionResponse>> CreateInteractionAsResponseAsync(

            global::Soniox.CreateInteractionPayload request,
            global::Soniox.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default)
        {
            request = request ?? throw new global::System.ArgumentNullException(nameof(request));

            PrepareArguments(
                client: HttpClient);
            PrepareCreateInteractionArguments(
                httpClient: HttpClient,
                request: request);


            var __authorizations = global::Soniox.EndPointSecurityResolver.ResolveAuthorizations(
                availableAuthorizations: Authorizations,
                securityRequirements: s_CreateInteractionSecurityRequirements,
                operationName: "CreateInteractionAsync");

            using var __timeoutCancellationTokenSource = global::Soniox.AutoSDKRequestOptionsSupport.CreateTimeoutCancellationTokenSource(
                clientOptions: Options,
                requestOptions: requestOptions,
                cancellationToken: cancellationToken);
            var __effectiveCancellationToken = __timeoutCancellationTokenSource?.Token ?? cancellationToken;
            var __effectiveReadResponseAsString = global::Soniox.AutoSDKRequestOptionsSupport.GetReadResponseAsString(
                clientOptions: Options,
                requestOptions: requestOptions,
                fallbackValue: ReadResponseAsString);
            var __maxAttempts = global::Soniox.AutoSDKRequestOptionsSupport.GetMaxAttempts(
                clientOptions: Options,
                requestOptions: requestOptions,
                supportsRetry: true);

            global::System.Net.Http.HttpRequestMessage __CreateHttpRequest()
            {

                            var __pathBuilder = new global::Soniox.PathBuilder(
                                path: "/v1/interactions",
                                baseUri: HttpClient.BaseAddress ?? new global::System.Uri("https://api.soniox.com/", global::System.UriKind.RelativeOrAbsolute));
                            var __path = __pathBuilder.ToString();
                __path = global::Soniox.AutoSDKRequestOptionsSupport.AppendQueryParameters(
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
                            var __httpRequestContentBody = request.ToJson(JsonSerializerContext);
                            var __httpRequestContent = new global::System.Net.Http.StringContent(
                                content: __httpRequestContentBody,
                                encoding: global::System.Text.Encoding.UTF8,
                                mediaType: "application/json");
                            __httpRequest.Content = __httpRequestContent;
                global::Soniox.AutoSDKRequestOptionsSupport.ApplyHeaders(
                    request: __httpRequest,
                    clientHeaders: Options.Headers,
                    requestHeaders: requestOptions?.Headers);

                PrepareRequest(
                    client: HttpClient,
                    request: __httpRequest);
                PrepareCreateInteractionRequest(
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
                    await global::Soniox.AutoSDKRequestOptionsSupport.OnBeforeRequestAsync(
                            clientOptions: Options,
                            context: global::Soniox.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "CreateInteraction",
                                methodName: "CreateInteractionAsync",
                                pathTemplate: "\"/v1/interactions\"",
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
                completionOption: global::Soniox.AutoSDKRequestOptionsSupport.GetCompletionOption(clientOptions: Options, requestOptions: requestOptions, fallbackValue: global::System.Net.Http.HttpCompletionOption.ResponseContentRead),
                cancellationToken: __effectiveCancellationToken).ConfigureAwait(false);
                    }
                    catch (global::System.Net.Http.HttpRequestException __exception)
                    {
                        var __retryDelay = global::Soniox.AutoSDKRequestOptionsSupport.GetRetryDelay(
                            clientOptions: Options,
                            requestOptions: requestOptions,
                            response: null,
                            attempt: __attempt);
                        var __willRetry = __attempt < __maxAttempts && !__effectiveCancellationToken.IsCancellationRequested;
                        await global::Soniox.AutoSDKRequestOptionsSupport.OnAfterErrorAsync(
                            clientOptions: Options,
                            context: global::Soniox.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "CreateInteraction",
                                methodName: "CreateInteractionAsync",
                                pathTemplate: "\"/v1/interactions\"",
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
                        await global::Soniox.AutoSDKRequestOptionsSupport.DelayBeforeRetryAsync(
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
                            await global::Soniox.AutoSDKRequestOptionsSupport.OnResponseHeadersAsync(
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
                        global::Soniox.AutoSDKRequestOptionsSupport.ShouldRetryStatusCode(__response.StatusCode))
                    {
                        var __retryDelay = global::Soniox.AutoSDKRequestOptionsSupport.GetRetryDelay(
                            clientOptions: Options,
                            requestOptions: requestOptions,
                            response: __response,
                            attempt: __attempt);
                        await global::Soniox.AutoSDKRequestOptionsSupport.OnAfterErrorAsync(
                            clientOptions: Options,
                            context: global::Soniox.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "CreateInteraction",
                                methodName: "CreateInteractionAsync",
                                pathTemplate: "\"/v1/interactions\"",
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
                        await global::Soniox.AutoSDKRequestOptionsSupport.DelayBeforeRetryAsync(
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
                ProcessCreateInteractionResponse(
                    httpClient: HttpClient,
                    httpResponseMessage: __response);
                if (__response.IsSuccessStatusCode)
                {
                    await global::Soniox.AutoSDKRequestOptionsSupport.OnAfterSuccessAsync(
                            clientOptions: Options,
                            context: global::Soniox.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "CreateInteraction",
                                methodName: "CreateInteractionAsync",
                                pathTemplate: "\"/v1/interactions\"",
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
                    await global::Soniox.AutoSDKRequestOptionsSupport.OnAfterErrorAsync(
                            clientOptions: Options,
                            context: global::Soniox.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "CreateInteraction",
                                methodName: "CreateInteractionAsync",
                                pathTemplate: "\"/v1/interactions\"",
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
                            // Invalid request.  Error types: - `invalid_request`: The request body is invalid. `validation_errors` lists each problem. - `model_not_available`: The model does not exist or is not available. See `GET /v1/interaction-models`. - `voice_not_found`, `voice_not_ready`, `voice_not_prepared`, `voice_failed`: The cloned voice set as `voice` cannot be used. After `voice_not_ready`, retry once the voice is ready. - `webrtc_not_available`: The region of this endpoint does not offer the WebRTC transport. Use the `websocket` transport.
                            if ((int)__response.StatusCode == 400)
                            {
                                string? __content_400 = null;
                                global::System.Exception? __exception_400 = null;
                                global::Soniox.ApiError? __value_400 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_400 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                        __value_400 = __content_400 is not { Length: > 0 } ? null : global::Soniox.ApiError.FromJson(__content_400, JsonSerializerContext);
                                    }
                                    else
                                    {
                                        __content_400 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);

                                        __value_400 = __content_400 is not { Length: > 0 } ? null : global::Soniox.ApiError.FromJson(__content_400, JsonSerializerContext);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_400 = __ex;
                                }


                                throw global::Soniox.ApiException<global::Soniox.ApiError>.Create(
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
                            // Authentication error.
                            if ((int)__response.StatusCode == 401)
                            {
                                string? __content_401 = null;
                                global::System.Exception? __exception_401 = null;
                                global::Soniox.ApiError? __value_401 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_401 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                        __value_401 = __content_401 is not { Length: > 0 } ? null : global::Soniox.ApiError.FromJson(__content_401, JsonSerializerContext);
                                    }
                                    else
                                    {
                                        __content_401 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);

                                        __value_401 = __content_401 is not { Length: > 0 } ? null : global::Soniox.ApiError.FromJson(__content_401, JsonSerializerContext);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_401 = __ex;
                                }


                                throw global::Soniox.ApiException<global::Soniox.ApiError>.Create(
                                    statusCode: __response.StatusCode,
                                    message: __content_401 is { Length: > 0 } ? __content_401 : __response.ReasonPhrase ?? string.Empty,
                                    innerException: __exception_401,
                                    responseBody: __content_401,
                                    responseObject: __value_401,
                                    responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                        __response.Headers,
                                        h => h.Key,
                                        h => h.Value));
                            }
                            // Payment required.  Error types: - `organization_balance_exhausted`: The organization's prepaid balance is exhausted. [Top up the balance](https://console.soniox.com/org/billing/overview) or enable autopay. - `organization_monthly_budget_exhausted`: The organization reached its monthly budget. [Raise the budget](https://console.soniox.com/org/limits), or retry next month. - `project_monthly_budget_exhausted`: The project reached its monthly budget. [Raise the budget](https://console.soniox.com/org/projects/limits), or retry next month.
                            if ((int)__response.StatusCode == 402)
                            {
                                string? __content_402 = null;
                                global::System.Exception? __exception_402 = null;
                                global::Soniox.ApiError? __value_402 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_402 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                        __value_402 = __content_402 is not { Length: > 0 } ? null : global::Soniox.ApiError.FromJson(__content_402, JsonSerializerContext);
                                    }
                                    else
                                    {
                                        __content_402 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);

                                        __value_402 = __content_402 is not { Length: > 0 } ? null : global::Soniox.ApiError.FromJson(__content_402, JsonSerializerContext);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_402 = __ex;
                                }


                                throw global::Soniox.ApiException<global::Soniox.ApiError>.Create(
                                    statusCode: __response.StatusCode,
                                    message: __content_402 is { Length: > 0 } ? __content_402 : __response.ReasonPhrase ?? string.Empty,
                                    innerException: __exception_402,
                                    responseBody: __content_402,
                                    responseObject: __value_402,
                                    responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                        __response.Headers,
                                        h => h.Key,
                                        h => h.Value));
                            }
                            // Permission denied.  Error types: - `interactions_not_available_in_region`: The region of this endpoint does not offer interactions. Use the endpoint of a region that does. - `permission_denied`: The API key does not have permission for interactions.
                            if ((int)__response.StatusCode == 403)
                            {
                                string? __content_403 = null;
                                global::System.Exception? __exception_403 = null;
                                global::Soniox.ApiError? __value_403 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_403 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                        __value_403 = __content_403 is not { Length: > 0 } ? null : global::Soniox.ApiError.FromJson(__content_403, JsonSerializerContext);
                                    }
                                    else
                                    {
                                        __content_403 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);

                                        __value_403 = __content_403 is not { Length: > 0 } ? null : global::Soniox.ApiError.FromJson(__content_403, JsonSerializerContext);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_403 = __ex;
                                }


                                throw global::Soniox.ApiException<global::Soniox.ApiError>.Create(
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
                            // Rate / capacity limit exceeded.  Error types: - `limit_exceeded`: The project or organization reached its limit of requests per minute, or of stored interactions. `message` indicates the limit. Retry later, or delete interactions that are no longer needed.
                            if ((int)__response.StatusCode == 429)
                            {
                                string? __content_429 = null;
                                global::System.Exception? __exception_429 = null;
                                global::Soniox.ApiError? __value_429 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_429 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                        __value_429 = __content_429 is not { Length: > 0 } ? null : global::Soniox.ApiError.FromJson(__content_429, JsonSerializerContext);
                                    }
                                    else
                                    {
                                        __content_429 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);

                                        __value_429 = __content_429 is not { Length: > 0 } ? null : global::Soniox.ApiError.FromJson(__content_429, JsonSerializerContext);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_429 = __ex;
                                }


                                throw global::Soniox.ApiException<global::Soniox.ApiError>.Create(
                                    statusCode: __response.StatusCode,
                                    message: __content_429 is { Length: > 0 } ? __content_429 : __response.ReasonPhrase ?? string.Empty,
                                    innerException: __exception_429,
                                    responseBody: __content_429,
                                    responseObject: __value_429,
                                    responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                        __response.Headers,
                                        h => h.Key,
                                        h => h.Value));
                            }
                            // Internal server error.
                            if ((int)__response.StatusCode == 500)
                            {
                                string? __content_500 = null;
                                global::System.Exception? __exception_500 = null;
                                global::Soniox.ApiError? __value_500 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_500 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                        __value_500 = __content_500 is not { Length: > 0 } ? null : global::Soniox.ApiError.FromJson(__content_500, JsonSerializerContext);
                                    }
                                    else
                                    {
                                        __content_500 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);

                                        __value_500 = __content_500 is not { Length: > 0 } ? null : global::Soniox.ApiError.FromJson(__content_500, JsonSerializerContext);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_500 = __ex;
                                }


                                throw global::Soniox.ApiException<global::Soniox.ApiError>.Create(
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
                                ProcessCreateInteractionResponseContent(
                                    httpClient: HttpClient,
                                    httpResponseMessage: __response,
                                    content: ref __content);

                                try
                                {
                                    __response.EnsureSuccessStatusCode();

                                    var __value = global::Soniox.CreateInteractionResponse.FromJson(__content, JsonSerializerContext) ??
                                        throw new global::System.InvalidOperationException($"Response deserialization failed for \"{__content}\" ");
                                    return new global::Soniox.AutoSDKHttpResponse<global::Soniox.CreateInteractionResponse>(
                                        statusCode: __response.StatusCode,
                                        headers: global::Soniox.AutoSDKHttpResponse.CreateHeaders(__response),
                                        requestUri: __response.RequestMessage?.RequestUri,
                                        body: __value);
                                }
                                catch (global::System.Exception __ex)
                                {
                                    throw global::Soniox.ApiException.Create(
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

                                    var __value = await global::Soniox.CreateInteractionResponse.FromJsonStreamAsync(__content, JsonSerializerContext).ConfigureAwait(false) ??
                                        throw new global::System.InvalidOperationException("Response deserialization failed.");
                                    return new global::Soniox.AutoSDKHttpResponse<global::Soniox.CreateInteractionResponse>(
                                        statusCode: __response.StatusCode,
                                        headers: global::Soniox.AutoSDKHttpResponse.CreateHeaders(__response),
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

                                    throw global::Soniox.ApiException.Create(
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
        /// Create interaction<br/>
        /// Clients can use this endpoint to create an interaction for a client to connect to. The server returns the WebSocket URL of the interaction and a single-use temporary API key. A backend service can pass both to a client that must not hold the Soniox Project API key, such as a browser. The client must connect before `expires_at`. Otherwise the server ends the interaction with the end reason `never_connected`.<br/>
        /// A backend service can also create an interaction and connect to it in one step: the backend service opens the WebSocket with its Soniox Project API key, and sends a `create` message. See [WebSocket API](https://docs.soniox.com/api-reference/interactions/websocket-api).
        /// </summary>
        /// <param name="instructions">
        /// Instructions that define Omnio's role, behavior, business rules and procedures. The tool definitions count toward the same maximum length. See [Instructions](https://docs.soniox.com/omnio/instructions).
        /// </param>
        /// <param name="voice">
        /// Voice that Omnio speaks with: the `id` of a Soniox voice of the model, or the ID of a cloned voice of the project. See [Voices](https://docs.soniox.com/omnio/voices).
        /// </param>
        /// <param name="speed">
        /// Speaking speed, where 1 is the normal speed of the voice. Applies to the whole interaction. If not set, the default speed of the model is used. See [Speed](https://docs.soniox.com/omnio/voices#speed).
        /// </param>
        /// <param name="recognitionContext">
        /// Domain, names and terms that the user may say, to help Omnio recognize the speech of the user. Limited to the [maximum size of recognition context](https://docs.soniox.com/omnio/limits-and-quotas#max-recognition-context-size) of the model. See [Recognition context](https://docs.soniox.com/omnio/recognition-context).
        /// </param>
        /// <param name="languageHints">
        /// Languages that the user is expected to speak, as codes from the `languages` of the model. Up to 20. Hints improve recognition and do not limit the languages that Omnio speaks. In a single-language interaction, only the initial language can be set. See [Languages](https://docs.soniox.com/omnio/languages).
        /// </param>
        /// <param name="initialLanguage">
        /// Language that Omnio starts the interaction in, as a code from the `languages` of the model. If not set, the first language hint is used, or English if there are no hints. See [Languages](https://docs.soniox.com/omnio/languages).
        /// </param>
        /// <param name="singleLanguage">
        /// When `true`, Omnio keeps the whole interaction in the initial language. When `false`, Omnio answers in the language that the user speaks. If not set, Omnio follows the language of the user, unless the model runs every interaction in a single language. See [Languages](https://docs.soniox.com/omnio/languages).
        /// </param>
        /// <param name="opening">
        /// The party that speaks first when the interaction starts. See [Opening](https://docs.soniox.com/omnio/opening).
        /// </param>
        /// <param name="tools">
        /// Tools that Omnio can call: `function` tools, which the connected client runs, and `webhook` tools and `mcp` servers, which Soniox calls over HTTPS. Up to 64 tools, including at most 8 MCP servers. The tool definitions share the 48,000-character limit with `instructions`. If the tools cannot be set up when the interaction starts, the interaction ends with `tool_setup_failed`. See [Tools](https://docs.soniox.com/omnio/tools) and [Limits &amp; quotas](https://docs.soniox.com/omnio/limits-and-quotas#max-tools).
        /// </param>
        /// <param name="timezone">
        /// IANA time zone of the user, for example `Europe/Ljubljana`, for the current date and local time. If not set, UTC is used.
        /// </param>
        /// <param name="typingEnabled">
        /// When `true`, the user can type: the server accepts `user_text` messages. When `false`, the server rejects them with `user_text_rejected`.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="userEventsEnabled">
        /// When `true`, the server accepts `event` messages with the `source` `user`. When `false`, the server rejects them with `event_rejected`.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="systemEventsEnabled">
        /// When `true`, the server accepts `event` messages with the `source` `system`. When `false`, the server rejects them with `event_rejected`.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="inputAudioFormat">
        /// Format of the audio that the client sends. With `auto`, the container format is detected from the stream (aac, aiff, amr, asf, flac, mp3, ogg, wav, webm). The other values are raw encodings.<br/>
        /// Default Value: pcm_s16le
        /// </param>
        /// <param name="inputSampleRate">
        /// Sample rate of the audio that the client sends, in Hz, for raw formats. If not set, 16000. Leave unset with `auto`.
        /// </param>
        /// <param name="inputNumChannels">
        /// Number of channels of the audio that the client sends, for raw formats: 1 or 2. Stereo is mixed down to mono. If not set, 1. Leave unset with `auto`.
        /// </param>
        /// <param name="outputAudioFormat">
        /// Format of the audio of Omnio's output.<br/>
        /// Default Value: pcm_s16le
        /// </param>
        /// <param name="outputSampleRate">
        /// Sample rate of the audio of Omnio's output, in Hz. If not set, 8000 for `mulaw` and `alaw`, and 24000 for the other formats. `mulaw` and `alaw` support only 8000, `flac`, `aac` and `mp3` do not support 8000, and `opus` does not support 44100. See [Audio formats](https://docs.soniox.com/omnio/audio-formats#omnios-speech).
        /// </param>
        /// <param name="returnTimestamps">
        /// When `true`, `agent_output_audio` messages include per-character timestamps.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="voiceIsolationEnabled">
        /// When `true`, Omnio removes background noise and the voices of other people from the audio of the user. If not set, the default of the model is used. Disable voice isolation when several people share one microphone and Omnio should hear every speaker, or when the application already cleans the audio.
        /// </param>
        /// <param name="agentBackchannelsEnabled">
        /// When `true`, Omnio makes short sounds, such as "mhm", while the user speaks, to show that Omnio is listening. The parameter has no effect on a model that does not support these sounds. See [Backchannels](https://docs.soniox.com/omnio/playback-and-interruptions#backchannels).<br/>
        /// Default Value: true
        /// </param>
        /// <param name="transport">
        /// Transport that carries the audio of the interaction. With `websocket`, the client sends and receives the audio over `ws_url`. With `webrtc`, the client connects a WebRTC peer connection with `webrtc_url` and `ice_servers`, and the audio formats are fixed: `pcm_s16le` at 16000 Hz, mono, for the input, and at 48000 Hz for the output. See [WebRTC](https://docs.soniox.com/omnio/webrtc).<br/>
        /// Default Value: websocket
        /// </param>
        /// <param name="model">
        /// Interaction model, for example `omnio-v1`. See [Get interaction models](https://docs.soniox.com/api-reference/interactions/get_interaction_models).
        /// </param>
        /// <param name="maxDurationMs">
        /// Maximum time that the interaction can stay connected, in milliseconds. The interaction then ends with the end reason `max_duration`.<br/>
        /// Default Value: 3600000
        /// </param>
        /// <param name="clientReferenceId">
        /// Identifier that the client chooses for the interaction, such as the ID of a user, a ticket or a call. Up to the [maximum length of client reference ID](https://docs.soniox.com/omnio/limits-and-quotas#max-client-reference-id-length).
        /// </param>
        /// <param name="history">
        /// Earlier items of a conversation for Omnio to pick back up, in the shape of the items of the [transcript](https://docs.soniox.com/api-reference/interactions/get_interaction_transcript), so a transcript can be sent back unchanged. Up to 500 items and 50,000 characters. The items start the transcript of this interaction. See [Start from a history](https://docs.soniox.com/omnio/resume#start-from-a-history).
        /// </param>
        /// <param name="initialState">
        /// State of the application when the interaction starts, by name, such as the open page or the selected item. Up to 32 names of 1 to 64 letters, digits, `_`, `.` or `-`. Each value is text of up to 4,000 bytes, or `null` for a part of the application that no longer exists. Update the state later with `state` messages. See [State](https://docs.soniox.com/omnio/state).
        /// </param>
        /// <param name="connectTimeoutMs">
        /// Time that a client has to connect to the interaction, in milliseconds. The temporary API key expires at the same time, returned as `expires_at`.<br/>
        /// Default Value: 60000
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        public async global::System.Threading.Tasks.Task<global::Soniox.CreateInteractionResponse> CreateInteractionAsync(
            string instructions,
            string voice,
            string model,
            double? speed = default,
            global::Soniox.RecognitionContext? recognitionContext = default,
            global::System.Collections.Generic.IList<string>? languageHints = default,
            string? initialLanguage = default,
            bool? singleLanguage = default,
            global::Soniox.InteractionOpening? opening = default,
            global::System.Collections.Generic.IList<global::Soniox.ToolsItem>? tools = default,
            string? timezone = default,
            bool? typingEnabled = default,
            bool? userEventsEnabled = default,
            bool? systemEventsEnabled = default,
            global::Soniox.CreateInteractionPayloadInputAudioFormat? inputAudioFormat = default,
            int? inputSampleRate = default,
            int? inputNumChannels = default,
            global::Soniox.CreateInteractionPayloadOutputAudioFormat? outputAudioFormat = default,
            int? outputSampleRate = default,
            bool? returnTimestamps = default,
            bool? voiceIsolationEnabled = default,
            bool? agentBackchannelsEnabled = default,
            global::Soniox.CreateInteractionPayloadTransport? transport = default,
            int? maxDurationMs = default,
            string? clientReferenceId = default,
            global::System.Collections.Generic.IList<global::Soniox.HistoryVariant1Item>? history = default,
            object? initialState = default,
            int? connectTimeoutMs = default,
            global::Soniox.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default)
        {
            var __request = new global::Soniox.CreateInteractionPayload
            {
                Instructions = instructions,
                Voice = voice,
                Speed = speed,
                RecognitionContext = recognitionContext,
                LanguageHints = languageHints,
                InitialLanguage = initialLanguage,
                SingleLanguage = singleLanguage,
                Opening = opening,
                Tools = tools,
                Timezone = timezone,
                TypingEnabled = typingEnabled,
                UserEventsEnabled = userEventsEnabled,
                SystemEventsEnabled = systemEventsEnabled,
                InputAudioFormat = inputAudioFormat,
                InputSampleRate = inputSampleRate,
                InputNumChannels = inputNumChannels,
                OutputAudioFormat = outputAudioFormat,
                OutputSampleRate = outputSampleRate,
                ReturnTimestamps = returnTimestamps,
                VoiceIsolationEnabled = voiceIsolationEnabled,
                AgentBackchannelsEnabled = agentBackchannelsEnabled,
                Transport = transport,
                Model = model,
                MaxDurationMs = maxDurationMs,
                ClientReferenceId = clientReferenceId,
                History = history,
                InitialState = initialState,
                ConnectTimeoutMs = connectTimeoutMs,
            };

            return await CreateInteractionAsync(
                request: __request,
                requestOptions: requestOptions,
                cancellationToken: cancellationToken).ConfigureAwait(false);
        }
    }
}