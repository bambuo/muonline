# GodotInstance

Inherits: Object

Provides access to an embedded Godot instance.

## Description

GodotInstance represents a running Godot instance that is controlled from an outside codebase, without a perpetual main loop. It is created by the C API libgodot_create_godot_instance. Only one may be created per process.

## Methods

void | focus_in()
void | focus_out()
bool | is_started()
bool | iteration()
void | pause()
void | resume()
bool | start()

---

## Method Descriptions

void focus_in() 

Notifies the instance that it is now in focus.

---

void focus_out() 

Notifies the instance that it is now not in focus.

---

bool is_started() 

Returns true if this instance has been fully started.

---

bool iteration() 

Runs a single iteration of the main loop. Returns true if the engine is attempting to quit.

---

void pause() 

Notifies the instance that it is going to be paused.

---

void resume() 

Notifies the instance that it is being resumed.

---

bool start() 

Finishes this instance's startup sequence. Returns true on success.
# HashingContext

Inherits: RefCounted < Object

Provides functionality for computing cryptographic hashes chunk by chunk.

## Description

The HashingContext class provides an interface for computing cryptographic hashes over multiple iterations. Useful for computing hashes of big files (so you don't have to load them all in memory), network streams, and data streams in general (so you don't have to hold buffers).

The HashType enum shows the supported hashing algorithms.

```
const CHUNK_SIZE = 1024
func hash_file(path):
    # Check that file exists.
    if not FileAccess.file_exists(path):
        return
    # Start an SHA-256 context.
    var ctx = HashingContext.new()
    ctx.start(HashingContext.HASH_SHA256)
    # Open the file to hash.
    var file = FileAccess.open(path, FileAccess.READ)
    # Update the context after reading each chunk.
    while file.get_position() < file.get_length():
        var remaining = file.get_length() - file.get_position()
        ctx.update(file.get_buffer(min(remaining, CHUNK_SIZE)))
    # Get the computed hash.
    var res = ctx.finish()
    # Print the result as hex string and array.
    printt(res.hex_encode(), Array(res))
```

```
public const int ChunkSize = 1024;
public void HashFile(string path)
{
    // Check that file exists.
    if (!FileAccess.FileExists(path))
    {
        return;
    }
    // Start an SHA-256 context.
    var ctx = new HashingContext();
    ctx.Start(HashingContext.HashType.Sha256);
    // Open the file to hash.
    using var file = FileAccess.Open(path, FileAccess.ModeFlags.Read);
    // Update the context after reading each chunk.
    while (file.GetPosition() < file.GetLength())
    {
        int remaining = (int)(file.GetLength() - file.GetPosition());
        ctx.Update(file.GetBuffer(Mathf.Min(remaining, ChunkSize)));
    }
    // Get the computed hash.
    byte[] res = ctx.Finish();
    // Print the result as hex string and array.
    GD.PrintT(res.HexEncode(), (Variant)res);
}
```

## Methods

PackedByteArray | finish()
Error | start(type: HashType)
Error | update(chunk: PackedByteArray)

---

## Enumerations

enum HashType
HashType HASH_MD5 = 0

Hashing algorithm: MD5.

HashType HASH_SHA1 = 1

Hashing algorithm: SHA-1.

HashType HASH_SHA256 = 2

Hashing algorithm: SHA-256.

---

## Method Descriptions

PackedByteArray finish() 

Closes the current context, and return the computed hash.

---

Error start(type: HashType) 

Starts a new hash computation of the given type (e.g. HASH_SHA256 to start computation of an SHA-256).

---

Error update(chunk: PackedByteArray) 

Updates the computation with the given chunk of data.
# HMACContext

Inherits: RefCounted < Object

Used to create an HMAC for a message using a key.

## Description

The HMACContext class is useful for advanced HMAC use cases, such as streaming the message as it supports creating the message over time rather than providing it all at once.

```
extends Node
var ctx = HMACContext.new()
func _ready():
    var key = "supersecret".to_utf8_buffer()
    var err = ctx.start(HashingContext.HASH_SHA256, key)
    assert(err == OK)
    var msg1 = "this is ".to_utf8_buffer()
    var msg2 = "super duper secret".to_utf8_buffer()
    err = ctx.update(msg1)
    assert(err == OK)
    err = ctx.update(msg2)
    assert(err == OK)
    var hmac = ctx.finish()
    print(hmac.hex_encode())
```

```
using Godot;
using System.Diagnostics;
public partial class MyNode : Node
{
    private HmacContext _ctx = new HmacContext();
    public override void _Ready()
    {
        byte[] key = "supersecret".ToUtf8Buffer();
        Error err = _ctx.Start(HashingContext.HashType.Sha256, key);
        Debug.Assert(err == Error.Ok);
        byte[] msg1 = "this is ".ToUtf8Buffer();
        byte[] msg2 = "super duper secret".ToUtf8Buffer();
        err = _ctx.Update(msg1);
        Debug.Assert(err == Error.Ok);
        err = _ctx.Update(msg2);
        Debug.Assert(err == Error.Ok);
        byte[] hmac = _ctx.Finish();
        GD.Print(hmac.HexEncode());
    }
}
```

## Methods

PackedByteArray | finish()
Error | start(hash_type: HashType, key: PackedByteArray)
Error | update(data: PackedByteArray)

---

## Method Descriptions

PackedByteArray finish() 

Returns the resulting HMAC. If the HMAC failed, an empty PackedByteArray is returned.

---

Error start(hash_type: HashType, key: PackedByteArray) 

Initializes the HMACContext. This method cannot be called again on the same HMACContext until finish() has been called.

---

Error update(data: PackedByteArray) 

Updates the message to be HMACed. This can be called multiple times before finish() is called to append data to the message, but cannot be called until start() has been called.
# HTTPClient

Inherits: RefCounted < Object

Low-level hyper-text transfer protocol client.

## Description

Hyper-text transfer protocol client (sometimes called "User Agent"). Used to make HTTP requests to download web content, upload files and other data or to communicate with various services, among other use cases.

See the HTTPRequest node for a higher-level alternative.

Note: This client only needs to connect to a host once (see connect_to_host()) to send multiple requests. Because of this, methods that take URLs usually take just the part after the host instead of the full URL, as the client is already connected to a host. See request() for a full example and to get started.

An HTTPClient should be reused between multiple requests or to connect to different hosts instead of creating one client per request. Supports Transport Layer Security (TLS), including server certificate verification. HTTP status codes in the 2xx range indicate success, 3xx redirection (i.e. "try again, but over here"), 4xx something was wrong with the request, and 5xx something went wrong on the server's side.

For more information on HTTP, see MDN's documentation on HTTP [https://developer.mozilla.org/en-US/docs/Web/HTTP] (or read RFC 2616 [https://tools.ietf.org/html/rfc2616] to get it straight from the source).

Note: When exporting to Android, make sure to enable the INTERNET permission in the Android export preset before exporting the project or using one-click deploy. Otherwise, network communication of any kind will be blocked by Android.

Note: It's recommended to use transport encryption (TLS) and to avoid sending sensitive information (such as login credentials) in HTTP GET URL parameters. Consider using HTTP POST requests or HTTP headers for such information instead.

Note: When performing HTTP requests from a project exported to Web, keep in mind the remote server may not allow requests from foreign origins due to CORS [https://developer.mozilla.org/en-US/docs/Web/HTTP/CORS]. If you host the server in question, you should modify its backend to allow requests from foreign origins by adding the Access-Control-Allow-Origin: * HTTP header.

Note: TLS support is currently limited to TLSv1.2 and TLSv1.3. Attempting to connect to a server that only supports older (insecure) TLS versions will return an error.

Warning: TLS certificate revocation and certificate pinning are currently not supported. Revoked certificates are accepted as long as they are otherwise valid. If this is a concern, you may want to use automatically managed certificates with a short validity period.

## Tutorials

- HTTP client class
- TLS certificates

## Properties

bool | blocking_mode_enabled | false
StreamPeer | connection |
int | read_chunk_size | 65536

## Methods

void | close()
Error | connect_to_host(host: String, port: int = -1, tls_options: TLSOptions = null)
int | get_response_body_length() const
int | get_response_code() const
PackedStringArray | get_response_headers()
Dictionary | get_response_headers_as_dictionary()
Status | get_status() const
bool | has_response() const
bool | is_response_chunked() const
Error | poll()
String | query_string_from_dict(fields: Dictionary)
PackedByteArray | read_response_body_chunk()
Error | request(method: Method, url: String, headers: PackedStringArray, body: String = "")
Error | request_raw(method: Method, url: String, headers: PackedStringArray, body: PackedByteArray)
void | set_http_proxy(host: String, port: int)
void | set_https_proxy(host: String, port: int)

---

## Enumerations

enum Method
Method METHOD_GET = 0

HTTP GET method. The GET method requests a representation of the specified resource. Requests using GET should only retrieve data.

Method METHOD_HEAD = 1

HTTP HEAD method. The HEAD method asks for a response identical to that of a GET request, but without the response body. This is useful to request metadata like HTTP headers or to check if a resource exists.

Method METHOD_POST = 2

HTTP POST method. The POST method is used to submit an entity to the specified resource, often causing a change in state or side effects on the server. This is often used for forms and submitting data or uploading files.

Method METHOD_PUT = 3

HTTP PUT method. The PUT method asks to replace all current representations of the target resource with the request payload. (You can think of POST as "create or update" and PUT as "update", although many services tend to not make a clear distinction or change their meaning).

Method METHOD_DELETE = 4

HTTP DELETE method. The DELETE method requests to delete the specified resource.

Method METHOD_OPTIONS = 5

HTTP OPTIONS method. The OPTIONS method asks for a description of the communication options for the target resource. Rarely used.

Method METHOD_TRACE = 6

HTTP TRACE method. The TRACE method performs a message loop-back test along the path to the target resource. Returns the entire HTTP request received in the response body. Rarely used.

Method METHOD_CONNECT = 7

HTTP CONNECT method. The CONNECT method establishes a tunnel to the server identified by the target resource. Rarely used.

Method METHOD_PATCH = 8

HTTP PATCH method. The PATCH method is used to apply partial modifications to a resource.

Method METHOD_MAX = 9

Represents the size of the Method enum.

---

enum Status
Status STATUS_DISCONNECTED = 0

Status: Disconnected from the server.

Status STATUS_RESOLVING = 1

Status: Currently resolving the hostname for the given URL into an IP.

Status STATUS_CANT_RESOLVE = 2

Status: DNS failure: Can't resolve the hostname for the given URL.

Status STATUS_CONNECTING = 3

Status: Currently connecting to server.

Status STATUS_CANT_CONNECT = 4

Status: Can't connect to the server.

Status STATUS_CONNECTED = 5

Status: Connection established.

Status STATUS_REQUESTING = 6

Status: Currently sending request.

Status STATUS_BODY = 7

Status: HTTP body received.

Status STATUS_CONNECTION_ERROR = 8

Status: Error in HTTP connection.

Status STATUS_TLS_HANDSHAKE_ERROR = 9

Status: Error in TLS handshake.

---

enum ResponseCode
ResponseCode RESPONSE_CONTINUE = 100

HTTP status code 100 Continue. Interim response that indicates everything so far is OK and that the client should continue with the request (or ignore this status if already finished).

ResponseCode RESPONSE_SWITCHING_PROTOCOLS = 101

HTTP status code 101 Switching Protocol. Sent in response to an Upgrade request header by the client. Indicates the protocol the server is switching to.

ResponseCode RESPONSE_PROCESSING = 102

HTTP status code 102 Processing (WebDAV). Indicates that the server has received and is processing the request, but no response is available yet.

ResponseCode RESPONSE_OK = 200

HTTP status code 200 OK. The request has succeeded. Default response for successful requests. Meaning varies depending on the request:

- METHOD_GET: The resource has been fetched and is transmitted in the message body.
- METHOD_HEAD: The entity headers are in the message body.
- METHOD_POST: The resource describing the result of the action is transmitted in the message body.
- METHOD_TRACE: The message body contains the request message as received by the server.

ResponseCode RESPONSE_CREATED = 201

HTTP status code 201 Created. The request has succeeded and a new resource has been created as a result of it. This is typically the response sent after a PUT request.

ResponseCode RESPONSE_ACCEPTED = 202

HTTP status code 202 Accepted. The request has been received but not yet acted upon. It is non-committal, meaning that there is no way in HTTP to later send an asynchronous response indicating the outcome of processing the request. It is intended for cases where another process or server handles the request, or for batch processing.

ResponseCode RESPONSE_NON_AUTHORITATIVE_INFORMATION = 203

HTTP status code 203 Non-Authoritative Information. This response code means returned meta-information set is not exact set as available from the origin server, but collected from a local or a third party copy. Except this condition, 200 OK response should be preferred instead of this response.

ResponseCode RESPONSE_NO_CONTENT = 204

HTTP status code 204 No Content. There is no content to send for this request, but the headers may be useful. The user-agent may update its cached headers for this resource with the new ones.

ResponseCode RESPONSE_RESET_CONTENT = 205

HTTP status code 205 Reset Content. The server has fulfilled the request and desires that the client resets the "document view" that caused the request to be sent to its original state as received from the origin server.

ResponseCode RESPONSE_PARTIAL_CONTENT = 206

HTTP status code 206 Partial Content. This response code is used because of a range header sent by the client to separate download into multiple streams.

ResponseCode RESPONSE_MULTI_STATUS = 207

HTTP status code 207 Multi-Status (WebDAV). A Multi-Status response conveys information about multiple resources in situations where multiple status codes might be appropriate.

ResponseCode RESPONSE_ALREADY_REPORTED = 208

HTTP status code 208 Already Reported (WebDAV). Used inside a DAV: propstat response element to avoid enumerating the internal members of multiple bindings to the same collection repeatedly.

ResponseCode RESPONSE_IM_USED = 226

HTTP status code 226 IM Used (WebDAV). The server has fulfilled a GET request for the resource, and the response is a representation of the result of one or more instance-manipulations applied to the current instance.

ResponseCode RESPONSE_MULTIPLE_CHOICES = 300

HTTP status code 300 Multiple Choice. The request has more than one possible responses and there is no standardized way to choose one of the responses. User-agent or user should choose one of them.

ResponseCode RESPONSE_MOVED_PERMANENTLY = 301

HTTP status code 301 Moved Permanently. Redirection. This response code means the URI of requested resource has been changed. The new URI is usually included in the response.

ResponseCode RESPONSE_FOUND = 302

HTTP status code 302 Found. Temporary redirection. This response code means the URI of requested resource has been changed temporarily. New changes in the URI might be made in the future. Therefore, this same URI should be used by the client in future requests.

ResponseCode RESPONSE_SEE_OTHER = 303

HTTP status code 303 See Other. The server is redirecting the user agent to a different resource, as indicated by a URI in the Location header field, which is intended to provide an indirect response to the original request.

ResponseCode RESPONSE_NOT_MODIFIED = 304

HTTP status code 304 Not Modified. A conditional GET or HEAD request has been received and would have resulted in a 200 OK response if it were not for the fact that the condition evaluated to false.

ResponseCode RESPONSE_USE_PROXY = 305

Deprecated: Many clients ignore this response code for security reasons. It is also deprecated by the HTTP standard.

HTTP status code 305 Use Proxy.

ResponseCode RESPONSE_SWITCH_PROXY = 306

Deprecated: Many clients ignore this response code for security reasons. It is also deprecated by the HTTP standard.

HTTP status code 306 Switch Proxy.

ResponseCode RESPONSE_TEMPORARY_REDIRECT = 307

HTTP status code 307 Temporary Redirect. The target resource resides temporarily under a different URI and the user agent MUST NOT change the request method if it performs an automatic redirection to that URI.

ResponseCode RESPONSE_PERMANENT_REDIRECT = 308

HTTP status code 308 Permanent Redirect. The target resource has been assigned a new permanent URI and any future references to this resource ought to use one of the enclosed URIs.

ResponseCode RESPONSE_BAD_REQUEST = 400

HTTP status code 400 Bad Request. The request was invalid. The server cannot or will not process the request due to something that is perceived to be a client error (e.g., malformed request syntax, invalid request message framing, invalid request contents, or deceptive request routing).

ResponseCode RESPONSE_UNAUTHORIZED = 401

HTTP status code 401 Unauthorized. Credentials required. The request has not been applied because it lacks valid authentication credentials for the target resource.

ResponseCode RESPONSE_PAYMENT_REQUIRED = 402

HTTP status code 402 Payment Required. This response code is reserved for future use. Initial aim for creating this code was using it for digital payment systems, however this is not currently used.

ResponseCode RESPONSE_FORBIDDEN = 403

HTTP status code 403 Forbidden. The client does not have access rights to the content, i.e. they are unauthorized, so server is rejecting to give proper response. Unlike 401, the client's identity is known to the server.

ResponseCode RESPONSE_NOT_FOUND = 404

HTTP status code 404 Not Found. The server can not find requested resource. Either the URL is not recognized or the endpoint is valid but the resource itself does not exist. May also be sent instead of 403 to hide existence of a resource if the client is not authorized.

ResponseCode RESPONSE_METHOD_NOT_ALLOWED = 405

HTTP status code 405 Method Not Allowed. The request's HTTP method is known by the server but has been disabled and cannot be used. For example, an API may forbid DELETE-ing a resource. The two mandatory methods, GET and HEAD, must never be disabled and should not return this error code.

ResponseCode RESPONSE_NOT_ACCEPTABLE = 406

HTTP status code 406 Not Acceptable. The target resource does not have a current representation that would be acceptable to the user agent, according to the proactive negotiation header fields received in the request. Used when negotiation content.

ResponseCode RESPONSE_PROXY_AUTHENTICATION_REQUIRED = 407

HTTP status code 407 Proxy Authentication Required. Similar to 401 Unauthorized, but it indicates that the client needs to authenticate itself in order to use a proxy.

ResponseCode RESPONSE_REQUEST_TIMEOUT = 408

HTTP status code 408 Request Timeout. The server did not receive a complete request message within the time that it was prepared to wait.

ResponseCode RESPONSE_CONFLICT = 409

HTTP status code 409 Conflict. The request could not be completed due to a conflict with the current state of the target resource. This code is used in situations where the user might be able to resolve the conflict and resubmit the request.

ResponseCode RESPONSE_GONE = 410

HTTP status code 410 Gone. The target resource is no longer available at the origin server and this condition is likely permanent.

ResponseCode RESPONSE_LENGTH_REQUIRED = 411

HTTP status code 411 Length Required. The server refuses to accept the request without a defined Content-Length header.

ResponseCode RESPONSE_PRECONDITION_FAILED = 412

HTTP status code 412 Precondition Failed. One or more conditions given in the request header fields evaluated to false when tested on the server.

ResponseCode RESPONSE_REQUEST_ENTITY_TOO_LARGE = 413

HTTP status code 413 Entity Too Large. The server is refusing to process a request because the request payload is larger than the server is willing or able to process.

ResponseCode RESPONSE_REQUEST_URI_TOO_LONG = 414

HTTP status code 414 Request-URI Too Long. The server is refusing to service the request because the request-target is longer than the server is willing to interpret.

ResponseCode RESPONSE_UNSUPPORTED_MEDIA_TYPE = 415

HTTP status code 415 Unsupported Media Type. The origin server is refusing to service the request because the payload is in a format not supported by this method on the target resource.

ResponseCode RESPONSE_REQUESTED_RANGE_NOT_SATISFIABLE = 416

HTTP status code 416 Requested Range Not Satisfiable. None of the ranges in the request's Range header field overlap the current extent of the selected resource or the set of ranges requested has been rejected due to invalid ranges or an excessive request of small or overlapping ranges.

ResponseCode RESPONSE_EXPECTATION_FAILED = 417

HTTP status code 417 Expectation Failed. The expectation given in the request's Expect header field could not be met by at least one of the inbound servers.

ResponseCode RESPONSE_IM_A_TEAPOT = 418

HTTP status code 418 I'm A Teapot. Any attempt to brew coffee with a teapot should result in the error code "418 I'm a teapot". The resulting entity body MAY be short and stout.

ResponseCode RESPONSE_MISDIRECTED_REQUEST = 421

HTTP status code 421 Misdirected Request. The request was directed at a server that is not able to produce a response. This can be sent by a server that is not configured to produce responses for the combination of scheme and authority that are included in the request URI.

ResponseCode RESPONSE_UNPROCESSABLE_ENTITY = 422

HTTP status code 422 Unprocessable Entity (WebDAV). The server understands the content type of the request entity (hence a 415 Unsupported Media Type status code is inappropriate), and the syntax of the request entity is correct (thus a 400 Bad Request status code is inappropriate) but was unable to process the contained instructions.

ResponseCode RESPONSE_LOCKED = 423

HTTP status code 423 Locked (WebDAV). The source or destination resource of a method is locked.

ResponseCode RESPONSE_FAILED_DEPENDENCY = 424

HTTP status code 424 Failed Dependency (WebDAV). The method could not be performed on the resource because the requested action depended on another action and that action failed.

ResponseCode RESPONSE_UPGRADE_REQUIRED = 426

HTTP status code 426 Upgrade Required. The server refuses to perform the request using the current protocol but might be willing to do so after the client upgrades to a different protocol.

ResponseCode RESPONSE_PRECONDITION_REQUIRED = 428

HTTP status code 428 Precondition Required. The origin server requires the request to be conditional.

ResponseCode RESPONSE_TOO_MANY_REQUESTS = 429

HTTP status code 429 Too Many Requests. The user has sent too many requests in a given amount of time (see "rate limiting"). Back off and increase time between requests or try again later.

ResponseCode RESPONSE_REQUEST_HEADER_FIELDS_TOO_LARGE = 431

HTTP status code 431 Request Header Fields Too Large. The server is unwilling to process the request because its header fields are too large. The request MAY be resubmitted after reducing the size of the request header fields.

ResponseCode RESPONSE_UNAVAILABLE_FOR_LEGAL_REASONS = 451

HTTP status code 451 Response Unavailable For Legal Reasons. The server is denying access to the resource as a consequence of a legal demand.

ResponseCode RESPONSE_INTERNAL_SERVER_ERROR = 500

HTTP status code 500 Internal Server Error. The server encountered an unexpected condition that prevented it from fulfilling the request.

ResponseCode RESPONSE_NOT_IMPLEMENTED = 501

HTTP status code 501 Not Implemented. The server does not support the functionality required to fulfill the request.

ResponseCode RESPONSE_BAD_GATEWAY = 502

HTTP status code 502 Bad Gateway. The server, while acting as a gateway or proxy, received an invalid response from an inbound server it accessed while attempting to fulfill the request. Usually returned by load balancers or proxies.

ResponseCode RESPONSE_SERVICE_UNAVAILABLE = 503

HTTP status code 503 Service Unavailable. The server is currently unable to handle the request due to a temporary overload or scheduled maintenance, which will likely be alleviated after some delay. Try again later.

ResponseCode RESPONSE_GATEWAY_TIMEOUT = 504

HTTP status code 504 Gateway Timeout. The server, while acting as a gateway or proxy, did not receive a timely response from an upstream server it needed to access in order to complete the request. Usually returned by load balancers or proxies.

ResponseCode RESPONSE_HTTP_VERSION_NOT_SUPPORTED = 505

HTTP status code 505 HTTP Version Not Supported. The server does not support, or refuses to support, the major version of HTTP that was used in the request message.

ResponseCode RESPONSE_VARIANT_ALSO_NEGOTIATES = 506

HTTP status code 506 Variant Also Negotiates. The server has an internal configuration error: the chosen variant resource is configured to engage in transparent content negotiation itself, and is therefore not a proper end point in the negotiation process.

ResponseCode RESPONSE_INSUFFICIENT_STORAGE = 507

HTTP status code 507 Insufficient Storage. The method could not be performed on the resource because the server is unable to store the representation needed to successfully complete the request.

ResponseCode RESPONSE_LOOP_DETECTED = 508

HTTP status code 508 Loop Detected. The server terminated an operation because it encountered an infinite loop while processing a request with "Depth: infinity". This status indicates that the entire operation failed.

ResponseCode RESPONSE_NOT_EXTENDED = 510

HTTP status code 510 Not Extended. The policy for accessing the resource has not been met in the request. The server should send back all the information necessary for the client to issue an extended request.

ResponseCode RESPONSE_NETWORK_AUTH_REQUIRED = 511

HTTP status code 511 Network Authentication Required. The client needs to authenticate to gain network access.

---

## Property Descriptions

bool blocking_mode_enabled = false 

- void set_blocking_mode(value: bool)
- bool is_blocking_mode_enabled()

If true, execution will block until all data is read from the response.

---

StreamPeer connection 

- void set_connection(value: StreamPeer)
- StreamPeer get_connection()

The connection to use for this client.

---

int read_chunk_size = 65536 

- void set_read_chunk_size(value: int)
- int get_read_chunk_size()

The size of the buffer used and maximum bytes to read per iteration. See read_response_body_chunk().

---

## Method Descriptions

void close() 

Closes the current connection, allowing reuse of this HTTPClient.

---

Error connect_to_host(host: String, port: int = -1, tls_options: TLSOptions = null) 

Connects to a host. This needs to be done before any requests are sent.

If no port is specified (or -1 is used), it is automatically set to 80 for HTTP and 443 for HTTPS. You can pass the optional tls_options parameter to customize the trusted certification authorities, or the common name verification when using HTTPS. See TLSOptions.client() and TLSOptions.client_unsafe().

---

int get_response_body_length() const 

Returns the response's body length.

Note: Some Web servers may not send a body length. In this case, the value returned will be -1. If using chunked transfer encoding, the body length will also be -1.

Note: This function always returns -1 on the Web platform due to browsers limitations.

---

int get_response_code() const 

Returns the response's HTTP status code.

---

PackedStringArray get_response_headers() 

Returns the response headers.

---

Dictionary get_response_headers_as_dictionary() 

Returns all response headers as a Dictionary. Each entry is composed by the header name, and a String containing the values separated by "; ". The casing is kept the same as the headers were received.

```gdscript
{
    "content-length": 12,
    "Content-Type": "application/json; charset=UTF-8",
}
```

---

Status get_status() const 

Returns a Status constant. Need to call poll() in order to get status updates.

---

bool has_response() const 

If true, this HTTPClient has a response available.

---

bool is_response_chunked() const 

If true, this HTTPClient has a response that is chunked.

---

Error poll() 

This needs to be called in order to have any request processed. Check results with get_status().

---

String query_string_from_dict(fields: Dictionary) 

Generates a GET/POST application/x-www-form-urlencoded style query string from a provided dictionary, e.g.:

```
var fields = { "username": "user", "password": "pass" }
var query_string = http_client.query_string_from_dict(fields)
# Returns "username=user&password=pass"
```

```
var fields = new Godot.Collections.Dictionary { { "username", "user" }, { "password", "pass" } };
string queryString = httpClient.QueryStringFromDict(fields);
// Returns "username=user&password=pass"
```

Furthermore, if a key has a null value, only the key itself is added, without equal sign and value. If the value is an array, for each value in it a pair with the same key is added.

```
var fields = { "single": 123, "not_valued": null, "multiple": [22, 33, 44] }
var query_string = http_client.query_string_from_dict(fields)
# Returns "single=123¬_valued&multiple=22&multiple=33&multiple=44"
```

```
var fields = new Godot.Collections.Dictionary
{
    { "single", 123 },
    { "notValued", default },
    { "multiple", new Godot.Collections.Array { 22, 33, 44 } },
};
string queryString = httpClient.QueryStringFromDict(fields);
// Returns "single=123¬_valued&multiple=22&multiple=33&multiple=44"
```

---

PackedByteArray read_response_body_chunk() 

Reads one chunk from the response.

---

Error request(method: Method, url: String, headers: PackedStringArray, body: String = "") 

Sends an HTTP request to the connected host with the given method.

The URL parameter is usually just the part after the host, so for https://example.com/index.php, it is /index.php. When sending requests to an HTTP proxy server, it should be an absolute URL. For METHOD_OPTIONS requests, * is also allowed. For METHOD_CONNECT requests, it should be the authority component (host:port).

headers are HTTP request headers.

To create a POST request with query strings to push to the server, do:

```
var fields = { "username": "user", "password": "pass" }
var query_string = http_client.query_string_from_dict(fields)
var headers = ["Content-Type: application/x-www-form-urlencoded", "Content-Length: " + str(query_string.length())]
var result = http_client.request(http_client.METHOD_POST, "/index.php", headers, query_string)
```

```
var fields = new Godot.Collections.Dictionary { { "username", "user" }, { "password", "pass" } };
string queryString = new HttpClient().QueryStringFromDict(fields);
string[] headers = ["Content-Type: application/x-www-form-urlencoded", $"Content-Length: {queryString.Length}"];
var result = new HttpClient().Request(HttpClient.Method.Post, "index.php", headers, queryString);
```

Note: The body parameter is ignored if method is METHOD_GET. This is because GET methods can't contain request data. As a workaround, you can pass request data as a query string in the URL. See String.uri_encode() for an example.

---

Error request_raw(method: Method, url: String, headers: PackedStringArray, body: PackedByteArray) 

Sends a raw HTTP request to the connected host with the given method.

The URL parameter is usually just the part after the host, so for https://example.com/index.php, it is /index.php. When sending requests to an HTTP proxy server, it should be an absolute URL. For METHOD_OPTIONS requests, * is also allowed. For METHOD_CONNECT requests, it should be the authority component (host:port).

headers are HTTP request headers.

Sends the body data raw, as a byte array and does not encode it in any way.

---

void set_http_proxy(host: String, port: int) 

Sets the proxy server for HTTP requests.

The proxy server is unset if host is empty or port is -1.

---

void set_https_proxy(host: String, port: int) 

Sets the proxy server for HTTPS requests.

The proxy server is unset if host is empty or port is -1.
# ImageFormatLoader

Inherits: RefCounted < Object

Inherited By: ImageFormatLoaderExtension

Base class to add support for specific image formats.

## Description

The engine supports multiple image formats out of the box (PNG, SVG, JPEG, WebP to name a few), but you can choose to implement support for additional image formats by extending ImageFormatLoaderExtension.

---

## Enumerations

flags LoaderFlags: 

LoaderFlags FLAG_NONE = 0

Default loading behavior. No processing is applied to the image.

LoaderFlags FLAG_FORCE_LINEAR = 1

If set, the image is converted from sRGB to linear encoding.

LoaderFlags FLAG_CONVERT_COLORS = 2

If set, a predefined color map is applied to the image. Used when ResourceImporterTexture.editor/convert_colors_with_editor_theme is true.
# ImageFormatLoaderExtension

Inherits: ImageFormatLoader < RefCounted < Object

Base class for creating ImageFormatLoader extensions (adding support for extra image formats).

## Description

The engine supports multiple image formats out of the box (PNG, SVG, JPEG, WebP to name a few), but you can choose to implement support for additional image formats by extending this class.

Be sure to respect the documented return types and values. You should create an instance of it, and call add_format_loader() to register that loader during the initialization phase.

## Methods

PackedStringArray | _get_recognized_extensions() virtual const
Error | _load_image(image: Image, fileaccess: FileAccess, flags: BitField[LoaderFlags], scale: float) virtual
void | add_format_loader()
void | remove_format_loader()

---

## Method Descriptions

PackedStringArray _get_recognized_extensions() virtual const 

Returns the list of file extensions for this image format. Files with the given extensions will be treated as image file and loaded using this class.

---

Error _load_image(image: Image, fileaccess: FileAccess, flags: BitField[LoaderFlags], scale: float) virtual 

Loads the content of fileaccess into the provided image.

---

void add_format_loader() 

Add this format loader to the engine, allowing it to recognize the file extensions returned by _get_recognized_extensions().

---

void remove_format_loader() 

Remove this format loader from the engine.
# Input

Inherits: Object

A singleton for handling inputs.

## Description

The Input singleton handles key presses, mouse buttons and movement, gamepads, and input actions. Actions and their events can be set in the Input Map tab in Project > Project Settings, or with the InputMap class.

Note: Input's methods reflect the global input state and are not affected by Control.accept_event() or Viewport.set_input_as_handled(), as those methods only deal with the way input is propagated in the SceneTree.

## Tutorials

- Inputs documentation index
- 2D Dodge The Creeps Demo [https://godotengine.org/asset-library/asset/2712]
- 3D Voxel Demo [https://godotengine.org/asset-library/asset/2755]

## Properties

bool | emulate_mouse_from_touch
bool | emulate_touch_from_mouse
bool | ignore_joypad_on_unfocused_application
MouseMode | mouse_mode
bool | use_accumulated_input

## Methods

void | action_press(action: StringName, strength: float = 1.0)
void | action_release(action: StringName)
void | add_joy_mapping(mapping: String, update_existing: bool = false)
void | clear_joy_motion_sensors_calibration(device: int)
void | flush_buffered_events()
Vector3 | get_accelerometer() const
float | get_action_raw_strength(action: StringName, exact_match: bool = false) const
float | get_action_strength(action: StringName, exact_match: bool = false) const
float | get_axis(negative_action: StringName, positive_action: StringName) const
Array[int] | get_connected_joypads()
CursorShape | get_current_cursor_shape() const
Vector3 | get_gravity() const
Vector3 | get_gyroscope() const
Vector3 | get_joy_accelerometer(device: int) const
float | get_joy_axis(device: int, axis: JoyAxis) const
Vector3 | get_joy_gravity(device: int) const
String | get_joy_guid(device: int) const
Vector3 | get_joy_gyroscope(device: int) const
Dictionary | get_joy_info(device: int) const
Dictionary | get_joy_motion_sensors_calibration(device: int) const
float | get_joy_motion_sensors_rate(device: int) const
String | get_joy_name(device: int)
float | get_joy_vibration_duration(device: int)
float | get_joy_vibration_remaining_duration(device: int)
Vector2 | get_joy_vibration_strength(device: int)
Vector2 | get_last_mouse_screen_velocity()
Vector2 | get_last_mouse_velocity()
Vector3 | get_magnetometer() const
BitField[MouseButtonMask] | get_mouse_button_mask() const
Vector2 | get_vector(negative_x: StringName, positive_x: StringName, negative_y: StringName, positive_y: StringName, deadzone: float = -1.0) const
bool | has_joy_light(device: int) const
bool | has_joy_motion_sensors(device: int) const
bool | has_joy_vibration(device: int) const
bool | is_action_just_pressed(action: StringName, exact_match: bool = false) const
bool | is_action_just_pressed_by_event(action: StringName, event: InputEvent, exact_match: bool = false) const
bool | is_action_just_released(action: StringName, exact_match: bool = false) const
bool | is_action_just_released_by_event(action: StringName, event: InputEvent, exact_match: bool = false) const
bool | is_action_pressed(action: StringName, exact_match: bool = false) const
bool | is_anything_pressed() const
bool | is_joy_button_pressed(device: int, button: JoyButton) const
bool | is_joy_known(device: int)
bool | is_joy_motion_sensors_calibrated(device: int) const
bool | is_joy_motion_sensors_calibrating(device: int) const
bool | is_joy_motion_sensors_enabled(device: int) const
bool | is_joy_vibrating(device: int)
bool | is_key_label_pressed(keycode: Key) const
bool | is_key_pressed(keycode: Key) const
bool | is_mouse_button_pressed(button: MouseButton) const
bool | is_physical_key_pressed(keycode: Key) const
void | parse_input_event(event: InputEvent)
void | remove_joy_mapping(guid: String)
void | set_accelerometer(value: Vector3)
void | set_custom_mouse_cursor(image: Resource, shape: CursorShape = 0, hotspot: Vector2 = Vector2(0, 0))
void | set_default_cursor_shape(shape: CursorShape = 0)
void | set_gravity(value: Vector3)
void | set_gyroscope(value: Vector3)
void | set_joy_light(device: int, color: Color)
void | set_joy_motion_sensors_calibration(device: int, calibration_info: Dictionary)
void | set_joy_motion_sensors_enabled(device: int, enable: bool)
void | set_magnetometer(value: Vector3)
bool | should_ignore_device(vendor_id: int, product_id: int) const
void | start_joy_motion_sensors_calibration(device: int)
void | start_joy_vibration(device: int, weak_magnitude: float, strong_magnitude: float, duration: float = 0)
void | stop_joy_motion_sensors_calibration(device: int)
void | stop_joy_vibration(device: int)
void | vibrate_handheld(duration_ms: int = 500, amplitude: float = -1.0)
void | warp_mouse(position: Vector2)

---

## Signals

joy_connection_changed(device: int, connected: bool) 

Emitted when a joypad device has been connected or disconnected.

---

## Enumerations

enum MouseMode
MouseMode MOUSE_MODE_VISIBLE = 0

Makes the mouse cursor visible if it is hidden.

MouseMode MOUSE_MODE_HIDDEN = 1

Makes the mouse cursor hidden if it is visible.

MouseMode MOUSE_MODE_CAPTURED = 2

Captures the mouse. The mouse will be hidden and its position locked at the center of the window manager's window.

Note: If you want to process the mouse's movement in this mode, you need to use InputEventMouseMotion.relative.

MouseMode MOUSE_MODE_CONFINED = 3

Confines the mouse cursor to the game window, and make it visible.

MouseMode MOUSE_MODE_CONFINED_HIDDEN = 4

Confines the mouse cursor to the game window, and make it hidden.

MouseMode MOUSE_MODE_MAX = 5

Max value of the MouseMode.

---

enum CursorShape
CursorShape CURSOR_ARROW = 0

Arrow cursor. Standard, default pointing cursor.

CursorShape CURSOR_IBEAM = 1

I-beam cursor. Usually used to show where the text cursor will appear when the mouse is clicked.

CursorShape CURSOR_POINTING_HAND = 2

Pointing hand cursor. Usually used to indicate the pointer is over a link or other interactable item.

CursorShape CURSOR_CROSS = 3

Cross cursor. Typically appears over regions in which a drawing operation can be performed or for selections.

CursorShape CURSOR_WAIT = 4

Wait cursor. Indicates that the application is busy performing an operation, and that it cannot be used during the operation (e.g. something is blocking its main thread).

CursorShape CURSOR_BUSY = 5

Busy cursor. Indicates that the application is busy performing an operation, and that it is still usable during the operation.

CursorShape CURSOR_DRAG = 6

Drag cursor. Usually displayed when dragging something.

Note: Windows lacks a dragging cursor, so CURSOR_DRAG is the same as CURSOR_MOVE for this platform.

CursorShape CURSOR_CAN_DROP = 7

Can drop cursor. Usually displayed when dragging something to indicate that it can be dropped at the current position.

CursorShape CURSOR_FORBIDDEN = 8

Forbidden cursor. Indicates that the current action is forbidden (for example, when dragging something) or that the control at a position is disabled.

CursorShape CURSOR_VSIZE = 9

Vertical resize mouse cursor. A double-headed vertical arrow. It tells the user they can resize the window or the panel vertically.

CursorShape CURSOR_HSIZE = 10

Horizontal resize mouse cursor. A double-headed horizontal arrow. It tells the user they can resize the window or the panel horizontally.

CursorShape CURSOR_BDIAGSIZE = 11

Window resize mouse cursor. The cursor is a double-headed arrow that goes from the bottom left to the top right. It tells the user they can resize the window or the panel both horizontally and vertically.

CursorShape CURSOR_FDIAGSIZE = 12

Window resize mouse cursor. The cursor is a double-headed arrow that goes from the top left to the bottom right, the opposite of CURSOR_BDIAGSIZE. It tells the user they can resize the window or the panel both horizontally and vertically.

CursorShape CURSOR_MOVE = 13

Move cursor. Indicates that something can be moved.

CursorShape CURSOR_VSPLIT = 14

Vertical split mouse cursor. On Windows, it's the same as CURSOR_VSIZE.

CursorShape CURSOR_HSPLIT = 15

Horizontal split mouse cursor. On Windows, it's the same as CURSOR_HSIZE.

CursorShape CURSOR_HELP = 16

Help cursor. Usually a question mark.

---

## Property Descriptions

bool emulate_mouse_from_touch 

- void set_emulate_mouse_from_touch(value: bool)
- bool is_emulating_mouse_from_touch()

If true, sends mouse input events when tapping or swiping on the touchscreen. See also ProjectSettings.input_devices/pointing/emulate_mouse_from_touch.

---

bool emulate_touch_from_mouse 

- void set_emulate_touch_from_mouse(value: bool)
- bool is_emulating_touch_from_mouse()

If true, sends touch input events when clicking or dragging the mouse. See also ProjectSettings.input_devices/pointing/emulate_touch_from_mouse.

---

bool ignore_joypad_on_unfocused_application 

- void set_ignore_joypad_on_unfocused_application(value: bool)
- bool is_ignoring_joypad_on_unfocused_application()

If true, joypad input (including motion sensors) and LED light changes will be ignored and joypad vibration will be stopped when the application is not focused.

---

MouseMode mouse_mode 

- void set_mouse_mode(value: MouseMode)
- MouseMode get_mouse_mode()

Controls the mouse mode.

---

bool use_accumulated_input 

- void set_use_accumulated_input(value: bool)
- bool is_using_accumulated_input()

If true, similar input events sent by the operating system are accumulated. When input accumulation is enabled, all input events generated during a frame will be merged and emitted when the frame is done rendering. Therefore, this limits the number of input method calls per second to the rendering FPS.

Input accumulation can be disabled to get slightly more precise/reactive input at the cost of increased CPU usage. In applications where drawing freehand lines is required, input accumulation should generally be disabled while the user is drawing the line to get results that closely follow the actual input.

Note: Input accumulation is enabled by default.

---

## Method Descriptions

void action_press(action: StringName, strength: float = 1.0) 

This will simulate pressing the specified action.

The strength can be used for non-boolean actions, it's ranged between 0 and 1 representing the intensity of the given action.

Note: This method will not cause any Node._input() calls. It is intended to be used with is_action_pressed() and is_action_just_pressed(). If you want to simulate _input, use parse_input_event() instead.

---

void action_release(action: StringName) 

If the specified action is already pressed, this will release it.

---

void add_joy_mapping(mapping: String, update_existing: bool = false) 

Adds a new mapping entry (in SDL2 format) to the mapping database. Optionally update already connected devices.

---

void clear_joy_motion_sensors_calibration(device: int) 

Experimental: This method may be changed or removed in future versions.

Clears the calibration information for the specified joypad's motion sensors, if it has any and if they were calibrated.

See start_joy_motion_sensors_calibration() for an example on how to use joypad motion sensors and calibration in your games.

Note: This feature is only supported on Windows, Linux, macOS, and iOS.

---

void flush_buffered_events() 

Sends all input events which are in the current buffer to the game loop. These events may have been buffered as a result of accumulated input (use_accumulated_input) or agile input flushing (ProjectSettings.input_devices/buffering/agile_event_flushing).

The engine will already do this itself at key execution points (at least once per frame). However, this can be useful in advanced cases where you want precise control over the timing of event handling.

---

Vector3 get_accelerometer() const 

Returns the acceleration in m/s² of the device's accelerometer sensor, if the device has one. Otherwise, the method returns Vector3.ZERO.

Note this method returns an empty Vector3 when running from the editor even when your device has an accelerometer. You must export your project to a supported device to read values from the accelerometer.

Note: This method only works on Android and iOS. On other platforms, it always returns Vector3.ZERO.

Note: For Android, ProjectSettings.input_devices/sensors/enable_accelerometer must be enabled.

---

float get_action_raw_strength(action: StringName, exact_match: bool = false) const 

Returns a value between 0 and 1 representing the raw intensity of the given action, ignoring the action's deadzone. In most cases, you should use get_action_strength() instead.

If exact_match is false, it ignores additional input modifiers for InputEventKey and InputEventMouseButton events, and the direction for InputEventJoypadMotion events.

---

float get_action_strength(action: StringName, exact_match: bool = false) const 

Returns a value between 0 and 1 representing the intensity of the given action. In a joypad, for example, the further away the axis (analog sticks or L2, R2 triggers) is from the dead zone, the closer the value will be to 1. If the action is mapped to a control that has no axis such as the keyboard, the value returned will be 0 or 1.

If exact_match is false, it ignores additional input modifiers for InputEventKey and InputEventMouseButton events, and the direction for InputEventJoypadMotion events.

---

float get_axis(negative_action: StringName, positive_action: StringName) const 

Get axis input by specifying two actions, one negative and one positive.

This is a shorthand for writing Input.get_action_strength("positive_action") - Input.get_action_strength("negative_action").

---

Array[int] get_connected_joypads() 

Returns an Array containing the device IDs of all currently connected joypads.

Note: The order of connected joypads can not be guaranteed to be the same after a project and/or the editor is restarted, because Godot doesn't save the order of joypad connections. Joypads are registered in the order they are discovered by Godot.

---

CursorShape get_current_cursor_shape() const 

Returns the currently assigned cursor shape.

---

Vector3 get_gravity() const 

Returns the gravity in m/s² of the device's accelerometer sensor, if the device has one. Otherwise, the method returns Vector3.ZERO.

Note: This method only works on Android and iOS. On other platforms, it always returns Vector3.ZERO.

Note: For Android, ProjectSettings.input_devices/sensors/enable_gravity must be enabled.

---

Vector3 get_gyroscope() const 

Returns the rotation rate in rad/s around a device's X, Y, and Z axes of the gyroscope sensor, if the device has one. Otherwise, the method returns Vector3.ZERO.

Note: This method only works on Android and iOS. On other platforms, it always returns Vector3.ZERO.

Note: For Android, ProjectSettings.input_devices/sensors/enable_gyroscope must be enabled.

---

Vector3 get_joy_accelerometer(device: int) const 

Experimental: This method may be changed or removed in future versions.

Returns the acceleration, including the force of gravity, in m/s² of the joypad's accelerometer sensor, if the joypad has one and it's currently enabled. Otherwise, the method returns Vector3.ZERO. See also get_joy_gravity() and set_joy_motion_sensors_enabled().

For a joypad held in front of you, the returned axes are defined as follows:

+X ... -X: left ... right;

+Y ... -Y: bottom ... top;

+Z ... -Z: farther ... closer.

The gravity part value is measured as a vector with length of 9.8 away from the center of the Earth, which is a negative Y value.

Note: This feature is only supported on Windows, Linux, and macOS. On iOS, joypad accelerometer sensor reading is not supported due to OS limitations.

---

float get_joy_axis(device: int, axis: JoyAxis) const 

Returns the current value of the joypad axis at index axis.

---

Vector3 get_joy_gravity(device: int) const 

Experimental: This method may be changed or removed in future versions.

Returns the gravity in m/s² of the joypad's accelerometer sensor, if the joypad has one and it's currently enabled. Otherwise, the method returns Vector3.ZERO. See also get_joy_accelerometer() and set_joy_motion_sensors_enabled().

For a joypad held in front of you, the returned axes are defined as follows:

+X ... -X: left ... right;

+Y ... -Y: bottom ... top;

+Z ... -Z: farther ... closer.

The gravity part value is measured as a vector with length of 9.8 away from the center of the Earth, which is a negative Y value.

Note: This feature is only supported on Windows, Linux, and macOS. On iOS, joypad accelerometer sensor reading is not supported due to OS limitations.

---

String get_joy_guid(device: int) const 

Returns an SDL-compatible device GUID on platforms that use gamepad remapping, e.g. 030000004c050000c405000000010000. Returns an empty string if it cannot be found. Godot uses SDL's internal mappings, supplemented by community-contributed mappings, to determine gamepad names and mappings based on this GUID.

On Windows, all XInput joypad GUIDs will be overridden by Godot to __XINPUT_DEVICE__, because their mappings are the same.

---

Vector3 get_joy_gyroscope(device: int) const 

Experimental: This method may be changed or removed in future versions.

Returns the rotation rate in rad/s around a joypad's X, Y, and Z axes of the gyroscope sensor, if the joypad has one and it's currently enabled. Otherwise, the method returns Vector3.ZERO. See also set_joy_motion_sensors_enabled().

The rotation is positive in the counter-clockwise direction.

For a joypad held in front of you, the returned axes are defined as follows:

X: Angular speed around the X axis (pitch);

Y: Angular speed around the Y axis (yaw);

Z: Angular speed around the Z axis (roll).

See start_joy_motion_sensors_calibration() for an example on how to use joypad gyroscope and gyroscope calibration in your games.

Note: This feature is only supported on Windows, Linux, macOS, and iOS.

---

Dictionary get_joy_info(device: int) const 

Returns a dictionary with extra platform-specific information about the device, e.g. the raw gamepad name from the OS or the Steam Input index.

On Windows, Linux, macOS, and iOS, the dictionary contains the following fields:

raw_name: The name of the controller as it came from the OS, before getting renamed by the controller database.

vendor_id: The USB vendor ID of the device.

product_id: The USB product ID of the device.

serial_number: The serial number of the device. This key won't be present if the serial number is unavailable.

The dictionary can also include the following fields under selected platforms:

steam_input_index: The Steam Input gamepad index (Windows, Linux, and macOS only). If the device is not a Steam Input device this key won't be present.

xinput_index: The index of the controller in the XInput system (Windows only). This key won't be present for devices not handled by XInput.

Note: The returned dictionary is always empty on Android and Web.

---

Dictionary get_joy_motion_sensors_calibration(device: int) const 

Experimental: This method may be changed or removed in future versions.

Returns the calibration information about the specified joypad's motion sensors in the form of a Dictionary, if it has any and if they have been calibrated, otherwise returns an empty Dictionary.

The dictionary contains the following fields:

gyroscope_offset: average offset in gyroscope values from Vector2.ZERO in rad/s.

See start_joy_motion_sensors_calibration() for an example on how to use joypad motion sensors and calibration in your games.

Note: This feature is only supported on Windows, Linux, macOS, and iOS.

---

float get_joy_motion_sensors_rate(device: int) const 

Experimental: This method may be changed or removed in future versions.

Returns the joypad's motion sensor rate in Hz, if the joypad has motion sensors and they're currently enabled. See also set_joy_motion_sensors_enabled().

Note: This feature is only supported on Windows, Linux, macOS, and iOS.

---

String get_joy_name(device: int) 

Returns the name of the joypad at the specified device index, e.g. PS4 Controller. Godot uses the SDL2 game controller database [https://github.com/gabomdq/SDL_GameControllerDB] to determine gamepad names.

---

float get_joy_vibration_duration(device: int) 

Returns the duration of the current vibration effect in seconds.

Note: This method returns the same value that was passed to start_joy_vibration(), and this value does not change when the joypad's vibration runs out, it only gets reset after a call to stop_joy_vibration().

If you want to check if a joypad is still vibrating, use is_joy_vibrating() instead.

---

float get_joy_vibration_remaining_duration(device: int) 

Experimental: This method may be changed or removed in future versions.

Returns the remaining duration of the current vibration effect in seconds.

---

Vector2 get_joy_vibration_strength(device: int) 

Returns the strength of the joypad vibration: x is the strength of the weak motor, and y is the strength of the strong motor.

Note: This method returns the same values that were passed to start_joy_vibration(), and these values do not change when the joypad's vibration runs out, they only get reset after a call to stop_joy_vibration().

If you want to check if a joypad is still vibrating, use is_joy_vibrating() instead.

---

Vector2 get_last_mouse_screen_velocity() 

Returns the last mouse velocity in screen coordinates. To provide a precise and jitter-free velocity, mouse velocity is only calculated every 0.1s. Therefore, mouse velocity will lag mouse movements.

---

Vector2 get_last_mouse_velocity() 

Returns the last mouse velocity. To provide a precise and jitter-free velocity, mouse velocity is only calculated every 0.1s. Therefore, mouse velocity will lag mouse movements.

---

Vector3 get_magnetometer() const 

Returns the magnetic field strength in micro-Tesla for all axes of the device's magnetometer sensor, if the device has one. Otherwise, the method returns Vector3.ZERO.

Note: This method only works on Android and iOS. On other platforms, it always returns Vector3.ZERO.

Note: For Android, ProjectSettings.input_devices/sensors/enable_magnetometer must be enabled.

---

BitField[MouseButtonMask] get_mouse_button_mask() const 

Returns mouse buttons as a bitmask. If multiple mouse buttons are pressed at the same time, the bits are added together. Equivalent to DisplayServer.mouse_get_button_state().

---

Vector2 get_vector(negative_x: StringName, positive_x: StringName, negative_y: StringName, positive_y: StringName, deadzone: float = -1.0) const 

Gets an input vector by specifying four actions for the positive and negative X and Y axes.

This method is useful when getting vector input, such as from a joystick, directional pad, arrows, or WASD. The vector has its length limited to 1 and has a circular deadzone, which is useful for using vector input as movement.

By default, the deadzone is automatically calculated from the average of the action deadzones. However, you can override the deadzone to be whatever you want (on the range of 0 to 1).

---

bool has_joy_light(device: int) const 

Returns true if the joypad has an LED light that can change colors and/or brightness. See also set_joy_light().

Note: This feature is only supported on Windows, Linux, macOS, and iOS.

---

bool has_joy_motion_sensors(device: int) const 

Experimental: This method may be changed or removed in future versions.

Returns true if the joypad has motion sensors (accelerometer and gyroscope).

Note: On iOS, joypad accelerometer sensor reading is not supported due to OS limitations.

Note: This feature is only supported on Windows, Linux, macOS, and iOS.

---

bool has_joy_vibration(device: int) const 

Returns true if the joypad supports vibration. See also start_joy_vibration().

Note: For macOS, vibration is only supported in macOS 11 and later. When connected via USB, vibration is only supported for major brand controllers (except Xbox One and Xbox Series X/S controllers) due to macOS limitations.

---

bool is_action_just_pressed(action: StringName, exact_match: bool = false) const 

Returns true when the user has started pressing the action event in the current frame or physics tick. It will only return true on the frame or tick that the user pressed down the button.

This is useful for code that needs to run only once when an action is pressed, instead of every frame while it's pressed.

If exact_match is false, it ignores additional input modifiers for InputEventKey and InputEventMouseButton events, and the direction for InputEventJoypadMotion events.

Note: Returning true does not imply that the action is still pressed. An action can be pressed and released again rapidly, and true will still be returned so as not to miss input.

Note: Due to keyboard ghosting, is_action_just_pressed() may return false even if one of the action's keys is pressed. See Input examples in the documentation for more information.

Note: During input handling (e.g. Node._input()), use InputEvent.is_action_pressed() instead to query the action state of the current event. See also is_action_just_pressed_by_event().

---

bool is_action_just_pressed_by_event(action: StringName, event: InputEvent, exact_match: bool = false) const 

Returns true when the user has started pressing the action event in the current frame or physics tick, and the first event that triggered action press in the current frame/physics tick was event. It will only return true on the frame or tick that the user pressed down the button.

This is useful for code that needs to run only once when an action is pressed, and the action is processed during input handling (e.g. Node._input()).

If exact_match is false, it ignores additional input modifiers for InputEventKey and InputEventMouseButton events, and the direction for InputEventJoypadMotion events.

Note: Returning true does not imply that the action is still pressed. An action can be pressed and released again rapidly, and true will still be returned so as not to miss input.

Note: Due to keyboard ghosting, is_action_just_pressed() may return false even if one of the action's keys is pressed. See Input examples in the documentation for more information.

---

bool is_action_just_released(action: StringName, exact_match: bool = false) const 

Returns true when the user stops pressing the action event in the current frame or physics tick. It will only return true on the frame or tick that the user releases the button.

Note: Returning true does not imply that the action is still not pressed. An action can be released and pressed again rapidly, and true will still be returned so as not to miss input.

If exact_match is false, it ignores additional input modifiers for InputEventKey and InputEventMouseButton events, and the direction for InputEventJoypadMotion events.

Note: During input handling (e.g. Node._input()), use InputEvent.is_action_released() instead to query the action state of the current event. See also is_action_just_released_by_event().

---

bool is_action_just_released_by_event(action: StringName, event: InputEvent, exact_match: bool = false) const 

Returns true when the user stops pressing the action event in the current frame or physics tick, and the first event that triggered action release in the current frame/physics tick was event. It will only return true on the frame or tick that the user releases the button.

This is useful when an action is processed during input handling (e.g. Node._input()).

Note: Returning true does not imply that the action is still not pressed. An action can be released and pressed again rapidly, and true will still be returned so as not to miss input.

If exact_match is false, it ignores additional input modifiers for InputEventKey and InputEventMouseButton events, and the direction for InputEventJoypadMotion events.

---

bool is_action_pressed(action: StringName, exact_match: bool = false) const 

Returns true if you are pressing the action event.

If exact_match is false, it ignores additional input modifiers for InputEventKey and InputEventMouseButton events, and the direction for InputEventJoypadMotion events.

Note: Due to keyboard ghosting, is_action_pressed() may return false even if one of the action's keys is pressed. See Input examples in the documentation for more information.

---

bool is_anything_pressed() const 

Returns true if any action, key, joypad button, or mouse button is being pressed. This will also return true if any action is simulated via code by calling action_press().

---

bool is_joy_button_pressed(device: int, button: JoyButton) const 

Returns true if you are pressing the joypad button at index button.

Note: If you want to check if a joypad button was just pressed, use Godot's input action system with is_action_just_pressed() or use the Node._input() method like this instead:

```
func _input(event):
    if event is InputEventJoypadButton and event.is_pressed() and event.button_index == JOY_BUTTON_A:
        pass # Your code here.
```

```
public override void _Input(InputEvent @event)
{
    if (@event is InputEventJoypadButton eventButton && eventButton.Pressed && eventButton.ButtonIndex == JoyButton.A)
    {
        // Your code here.
    }
}
```

---

bool is_joy_known(device: int) 

Returns true if the system knows the specified device. This means that it sets all button and axis indices. Unknown joypads are not expected to match these constants, but you can still retrieve events from them.

---

bool is_joy_motion_sensors_calibrated(device: int) const 

Experimental: This method may be changed or removed in future versions.

Returns true if the joypad's motion sensors have been calibrated.

See start_joy_motion_sensors_calibration() for an example on how to use joypad motion sensors and calibration in your games.

Note: This feature is only supported on Windows, Linux, macOS, and iOS.

---

bool is_joy_motion_sensors_calibrating(device: int) const 

Experimental: This method may be changed or removed in future versions.

Returns true if the joypad's motion sensors are currently being calibrated.

See start_joy_motion_sensors_calibration() for an example on how to use joypad motion sensors and calibration in your games.

Note: This feature is only supported on Windows, Linux, macOS, and iOS.

---

bool is_joy_motion_sensors_enabled(device: int) const 

Experimental: This method may be changed or removed in future versions.

Returns true if the requested joypad has motion sensors (accelerometer and gyroscope) and they are currently enabled. See also set_joy_motion_sensors_enabled() and has_joy_motion_sensors().

See start_joy_motion_sensors_calibration() for an example on how to use joypad motion sensors and calibration in your games.

Note: This feature is only supported on Windows, Linux, macOS, and iOS.

---

bool is_joy_vibrating(device: int) 

Experimental: This method may be changed or removed in future versions.

Returns true if the joypad is still vibrating after a call to start_joy_vibration().

Unlike get_joy_vibration_strength() and get_joy_vibration_duration(), this method returns false after the joypad's vibration runs out.

---

bool is_key_label_pressed(keycode: Key) const 

Returns true if you are pressing the key with the keycode printed on it. You can pass a Key constant or any Unicode character code.

Note: If you want to check if a key was just pressed by using its label, use Godot's input action system with is_action_just_pressed() or use the Node._input() method like this instead:

```
func _input(event):
    if event is InputEventKey and not event.is_echo() and event.is_pressed() and event.key_label == KEY_SPACE:
        pass # Your code here.
```

```
public override void _Input(InputEvent @event)
{
    if (@event is InputEventKey eventKey && !eventKey.IsEcho() && eventKey.Pressed && eventKey.KeyLabel == Key.Space)
    {
        // Your code here.
    }
}
```

---

bool is_key_pressed(keycode: Key) const 

Returns true if you are pressing the Latin key in the current keyboard layout. You can pass a Key constant.

is_key_pressed() is only recommended over is_physical_key_pressed() in non-game applications. This ensures that shortcut keys behave as expected depending on the user's keyboard layout, as keyboard shortcuts are generally dependent on the keyboard layout in non-game applications. If in doubt, use is_physical_key_pressed().

Note: Due to keyboard ghosting, is_key_pressed() may return false even if one of the action's keys is pressed. See Input examples in the documentation for more information.

Note: If you want to check if a key was just pressed by using its keycode, use Godot's input action system with is_action_just_pressed() or use the Node._input() method like this instead:

```
func _input(event):
    if event is InputEventKey and not event.is_echo() and event.is_pressed() and event.keycode == KEY_SPACE:
        pass # Your code here.
```

```
public override void _Input(InputEvent @event)
{
    if (@event is InputEventKey eventKey && !eventKey.IsEcho() && eventKey.Pressed && eventKey.Keycode == Key.Space)
    {
        // Your code here.
    }
}
```

---

bool is_mouse_button_pressed(button: MouseButton) const 

Returns true if you are pressing the mouse button specified with MouseButton.

Note: If you want to check if a mouse button was just pressed, use Godot's input action system with is_action_just_pressed() or use the Node._input() method like this instead:

```
func _input(event):
    if event is InputEventMouseButton and event.is_pressed() and event.button_index == MOUSE_BUTTON_LEFT:
        pass # Your code here.
```

```
public override void _Input(InputEvent @event)
{
    if (@event is InputEventMouseButton eventMouseButton && eventMouseButton.Pressed && eventMouseButton.ButtonIndex == MouseButton.Left)
    {
        // Your code here.
    }
}
```

---

bool is_physical_key_pressed(keycode: Key) const 

Returns true if you are pressing the key in the physical location on the 101/102-key US QWERTY keyboard. You can pass a Key constant.

is_physical_key_pressed() is recommended over is_key_pressed() for in-game actions, as it will make W/A/S/D layouts work regardless of the user's keyboard layout. is_physical_key_pressed() will also ensure that the top row number keys work on any keyboard layout. If in doubt, use is_physical_key_pressed().

Note: Due to keyboard ghosting, is_physical_key_pressed() may return false even if one of the action's keys is pressed. See Input examples in the documentation for more information.

Note: If you want to check if a key was just pressed by using its physical keycode, use Godot's input action system with is_action_just_pressed() or use the Node._input() method like this instead:

```
func _input(event):
    if event is InputEventKey and not event.is_echo() and event.is_pressed() and event.physical_keycode == KEY_SPACE:
        pass # Your code here.
```

```
public override void _Input(InputEvent @event)
{
    if (@event is InputEventKey eventKey && !eventKey.IsEcho() && eventKey.Pressed && eventKey.PhysicalKeycode == Key.Space)
    {
        // Your code here.
    }
}
```

---

void parse_input_event(event: InputEvent) 

Feeds an InputEvent to the game. Can be used to artificially trigger input events from code. Also generates Node._input() calls.

```
var cancel_event = InputEventAction.new()
cancel_event.action = "ui_cancel"
cancel_event.pressed = true
Input.parse_input_event(cancel_event)
```

```
var cancelEvent = new InputEventAction();
cancelEvent.Action = "ui_cancel";
cancelEvent.Pressed = true;
Input.ParseInputEvent(cancelEvent);
```

Note: Calling this function has no influence on the operating system. So for example sending an InputEventMouseMotion will not move the OS mouse cursor to the specified position (use warp_mouse() instead) and sending Alt/Cmd + Tab as InputEventKey won't toggle between active windows.

---

void remove_joy_mapping(guid: String) 

Removes all mappings from the internal database that match the given GUID. All currently connected joypads that use this GUID will become unmapped.

On Android, Godot will map to an internal fallback mapping.

---

void set_accelerometer(value: Vector3) 

Sets the acceleration value of the accelerometer sensor. Can be used for debugging on devices without a hardware sensor, for example in an editor on a PC.

Note: This value can be immediately overwritten by the hardware sensor value on Android and iOS.

---

void set_custom_mouse_cursor(image: Resource, shape: CursorShape = 0, hotspot: Vector2 = Vector2(0, 0)) 

Sets a custom mouse cursor image, which is only visible inside the game window, for the given mouse shape. The hotspot can also be specified. Passing null to the image parameter resets to the system cursor.

image can be either Texture2D or Image and its size must be lower than or equal to 256×256. To avoid rendering issues, sizes lower than or equal to 128×128 are recommended.

hotspot must be within image's size.

Note: AnimatedTextures aren't supported as custom mouse cursors. If using an AnimatedTexture, only the first frame will be displayed.

Note: The Lossless, Lossy or Uncompressed compression modes are recommended. The Video RAM compression mode can be used, but it will be decompressed on the CPU, which means loading times are slowed down and no memory is saved compared to lossless modes.

Note: On the web platform, the maximum allowed cursor image size is 128×128. Cursor images larger than 32×32 will also only be displayed if the mouse cursor image is entirely located within the page for security reasons [https://chromestatus.com/feature/5825971391299584].

---

void set_default_cursor_shape(shape: CursorShape = 0) 

Sets the default cursor shape to be used in the viewport instead of CURSOR_ARROW.

Note: If you want to change the default cursor shape for Control's nodes, use Control.mouse_default_cursor_shape instead.

Note: This method generates an InputEventMouseMotion to update cursor immediately.

---

void set_gravity(value: Vector3) 

Sets the gravity value of the accelerometer sensor. Can be used for debugging on devices without a hardware sensor, for example in an editor on a PC.

Note: This value can be immediately overwritten by the hardware sensor value on Android and iOS.

---

void set_gyroscope(value: Vector3) 

Sets the value of the rotation rate of the gyroscope sensor. Can be used for debugging on devices without a hardware sensor, for example in an editor on a PC.

Note: This value can be immediately overwritten by the hardware sensor value on Android and iOS.

---

void set_joy_light(device: int, color: Color) 

Sets the joypad's LED light, if available, to the specified color. See also has_joy_light().

Note: There is no way to get the color of the light from a joypad. If you need to know the assigned color, store it separately.

Note: This feature is only supported on Windows, Linux, macOS, and iOS.

---

void set_joy_motion_sensors_calibration(device: int, calibration_info: Dictionary) 

Experimental: This method may be changed or removed in future versions.

Sets the specified joypad's calibration information. See also get_joy_motion_sensors_calibration().

See start_joy_motion_sensors_calibration() for an example on how to use joypad motion sensors and calibration in your games.

Note: This feature is only supported on Windows, Linux, macOS, and iOS.

---

void set_joy_motion_sensors_enabled(device: int, enable: bool) 

Experimental: This method may be changed or removed in future versions.

Enables or disables the motion sensors (accelerometer and gyroscope), if available, on the specified joypad.

See start_joy_motion_sensors_calibration() for an example on how to use joypad motion sensors and calibration in your games.

It's recommended to disable the motion sensors when they're no longer being used, because otherwise it might drain the controller battery faster.

Note: This feature is only supported on Windows, Linux, macOS, and iOS.

---

void set_magnetometer(value: Vector3) 

Sets the value of the magnetic field of the magnetometer sensor. Can be used for debugging on devices without a hardware sensor, for example in an editor on a PC.

Note: This value can be immediately overwritten by the hardware sensor value on Android and iOS.

---

bool should_ignore_device(vendor_id: int, product_id: int) const 

Queries whether an input device should be ignored or not. Devices can be ignored by setting the environment variable SDL_GAMECONTROLLER_IGNORE_DEVICES. Read the SDL documentation [https://wiki.libsdl.org/SDL2] for more information.

Note: Some 3rd party tools can contribute to the list of ignored devices. For example, SteamInput creates virtual devices from physical devices for remapping purposes. To avoid handling the same input device twice, the original device is added to the ignore list.

---

void start_joy_motion_sensors_calibration(device: int) 

Experimental: This method may be changed or removed in future versions.

Starts the process of calibrating the specified joypad's gyroscope, if it has one.

Once a joypad's gyroscope has been calibrated correctly (e.g. laying still on a table without being rotated), get_joy_gyroscope() will return values close or equal to Vector3.ZERO when the joypad is not being rotated.

Here's an example of how to use joypad gyroscope and gyroscope calibration in your games:

```
const GYRO_SENSITIVITY = 10.0
func _ready():
    # In this example we only use the first connected joypad (id 0).
    if 0 not in Input.get_connected_joypads():
        return
    if not Input.has_joy_motion_sensors(0):
        return
    # We must enable the motion sensors before using them.
    Input.set_joy_motion_sensors_enabled(0, true)
    # (Tell the users here that they need to put their joypads on a flat surface and wait for confirmation.)
    # Start the calibration process.
    calibrate_motion()
func _process(delta):
    # Only move the object if the joypad motion sensors are calibrated.
    if Input.is_joy_motion_sensors_calibrated(0):
        move_object(delta)
func calibrate_motion():
    Input.start_joy_motion_sensors_calibration(0)
    # Wait for some time.
    await get_tree().create_timer(1.0).timeout
    Input.stop_joy_motion_sensors_calibration(0)
    # The joypad is now calibrated.
func move_object(delta):
    var node: Node3D = ... # Put your node here.
    var gyro := Input.get_joy_gyroscope(0)
    node.rotation.x -= -gyro.y * GYRO_SENSITIVITY * delta # Use rotation around the Y axis (yaw) here.
    node.rotation.y += -gyro.x * GYRO_SENSITIVITY * delta # Use rotation around the X axis (pitch) here.
```

```
private const float GyroSensitivity = 10.0;
public override void _Ready()
{
    // In this example we only use the first connected joypad (id 0).
    if (!Input.GetConnectedJoypads().Contains(0))
    {
        return;
    }
    if (!Input.HasJoyMotionSensors(0))
    {
        return;
    }
    // We must enable the accelerometer and the gyroscope before using them.
    Input.SetJoyMotionSensorsEnabled(0, true);
    // (Tell the users here that they need to put their joypads on a flat surface and wait for confirmation.)
    // Start the calibration process.
    CalibrateMotion();
}
public override void _Process(double delta)
{
    // Only move the object if the joypad motion sensors are calibrated.
    if (Input.IsJoyMotionSensorsCalibrated(0))
    {
        MoveObject(delta);
    }
}
private async Task CalibrateMotion()
{
    Input.StartJoyMotionSensorsCalibration(0);
    // Wait for some time.
    await ToSignal(GetTree().CreateTimer(1.0), SceneTreeTimer.SignalName.Timeout);
    Input.StopJoyMotionSensorsCalibration(0);
    // The joypad is now calibrated.
}
private void MoveObject(double delta)
{
    Node3D node = ... ; // Put your object here.
    Vector3 gyro = Input.GetJoyGyroscope(0);
    Vector3 rotation = node.Rotation;
    rotation.X -= -gyro.Y * GyroSensitivity * (float)delta; // Use rotation around the Y axis (yaw) here.
    rotation.Y += -gyro.X * GyroSensitivity * (float)delta; // Use rotation around the X axis (pitch) here.
    node.Rotation = rotation;
}
```

Note: Accelerometer sensor doesn't usually require calibration.

Note: This feature is only supported on Windows, Linux, macOS, and iOS.

---

void start_joy_vibration(device: int, weak_magnitude: float, strong_magnitude: float, duration: float = 0) 

Starts to vibrate the joypad. See also has_joy_vibration() and is_joy_vibrating().

Joypads usually come with two rumble motors, a strong and a weak one.

weak_magnitude is the strength of the weak motor (between 0.0 and 1.0).

strong_magnitude is the strength of the strong motor (between 0.0 and 1.0).

duration is the duration of the effect in seconds (a duration of 0.0 will try to play the vibration as long as possible, which is about 65 seconds).

The vibration can be stopped early by calling stop_joy_vibration().

See also get_joy_vibration_strength() and get_joy_vibration_duration().

Note: For macOS, vibration is only supported in macOS 11 and later. When connected via USB, vibration is only supported for major brand controllers (except Xbox One and Xbox Series X/S controllers) due to macOS limitations.

---

void stop_joy_motion_sensors_calibration(device: int) 

Experimental: This method may be changed or removed in future versions.

Stops the calibration process of the specified joypad's motion sensors.

See start_joy_motion_sensors_calibration() for an example on how to use joypad motion sensors and calibration in your games.

Note: This feature is only supported on Windows, Linux, macOS, and iOS.

---

void stop_joy_vibration(device: int) 

Stops the vibration of the joypad started with start_joy_vibration().

---

void vibrate_handheld(duration_ms: int = 500, amplitude: float = -1.0) 

Vibrate the handheld device for the specified duration in milliseconds.

amplitude is the strength of the vibration, as a value between 0.0 and 1.0. If set to -1.0, the default vibration strength of the device is used.

Note: This method is implemented on Android, iOS, and Web. It has no effect on other platforms.

Note: For Android, vibrate_handheld() requires enabling the VIBRATE permission in the export preset. Otherwise, vibrate_handheld() will have no effect.

Note: For iOS, specifying the duration is only supported in iOS 13 and later.

Note: For Web, the amplitude cannot be changed.

Note: Some web browsers such as Safari and Firefox for Android do not support vibrate_handheld().

Note: Device settings such as vibration on/off, "do not disturb" mode or specific haptic feedback on/off may prevent vibrate_handheld() effects.

---

void warp_mouse(position: Vector2) 

Sets the mouse position to the specified vector, provided in pixels and relative to an origin at the upper left corner of the currently focused Window Manager game window.

Mouse position is clipped to the limits of the screen resolution, or to the limits of the game window if MouseMode is set to MOUSE_MODE_CONFINED or MOUSE_MODE_CONFINED_HIDDEN.

Note: warp_mouse() is only supported on Windows, macOS and Linux. It has no effect on Android, iOS and Web.
# InputMap

Inherits: Object

A singleton that manages all InputEventActions.

## Description

Manages all InputEventAction which can be created/modified from the project settings menu Project > Project Settings > Input Map or in code with add_action() and action_add_event(). See Node._input().

## Tutorials

- Using InputEvent: InputMap

## Methods

void | action_add_event(action: StringName, event: InputEvent)
void | action_erase_event(action: StringName, event: InputEvent)
void | action_erase_events(action: StringName)
float | action_get_deadzone(action: StringName)
Array[InputEvent] | action_get_events(action: StringName)
bool | action_has_event(action: StringName, event: InputEvent)
void | action_set_deadzone(action: StringName, deadzone: float)
void | add_action(action: StringName, deadzone: float = 0.2)
void | erase_action(action: StringName)
bool | event_is_action(event: InputEvent, action: StringName, exact_match: bool = false) const
String | get_action_description(action: StringName) const
Array[StringName] | get_actions()
bool | has_action(action: StringName) const
void | load_from_project_settings()

---

## Signals

project_settings_loaded() 

Emitted when the ProjectSettings InputMap has been loaded.

---

## Method Descriptions

void action_add_event(action: StringName, event: InputEvent) 

Adds an InputEvent to an action. This InputEvent will trigger the action.

---

void action_erase_event(action: StringName, event: InputEvent) 

Removes an InputEvent from an action.

---

void action_erase_events(action: StringName) 

Removes all events from an action.

---

float action_get_deadzone(action: StringName) 

Returns a deadzone value for the action.

---

Array[InputEvent] action_get_events(action: StringName) 

Returns an array of InputEvents associated with a given action.

Note: When used in the editor (e.g. a tool script or EditorPlugin), this method will return events for the editor action. If you want to access your project's input binds from the editor, read the input/* settings from ProjectSettings.

---

bool action_has_event(action: StringName, event: InputEvent) 

Returns true if the action has the given InputEvent associated with it.

---

void action_set_deadzone(action: StringName, deadzone: float) 

Sets a deadzone value for the action.

---

void add_action(action: StringName, deadzone: float = 0.2) 

Adds an empty action to the InputMap with a configurable deadzone.

An InputEvent can then be added to this action with action_add_event().

---

void erase_action(action: StringName) 

Removes an action from the InputMap.

---

bool event_is_action(event: InputEvent, action: StringName, exact_match: bool = false) const 

Returns true if the given event is part of an existing action. This method ignores keyboard modifiers if the given InputEvent is not pressed (for proper release detection). See action_has_event() if you don't want this behavior.

If exact_match is false, it ignores additional input modifiers for InputEventKey and InputEventMouseButton events, and the direction for InputEventJoypadMotion events.

---

String get_action_description(action: StringName) const 

Returns the human-readable description of the given action.

---

Array[StringName] get_actions() 

Returns an array of all actions in the InputMap.

---

bool has_action(action: StringName) const 

Returns true if the InputMap has a registered action with the given name.

---

void load_from_project_settings() 

Clears all InputEventAction in the InputMap and load it anew from ProjectSettings.
# IntervalTweener

Inherits: Tweener < RefCounted < Object

Creates an idle interval in a Tween animation.

## Description

IntervalTweener is used to make delays in a tweening sequence. See Tween.tween_interval() for more usage information.

Note: Tween.tween_interval() is the only correct way to create IntervalTweener. Any IntervalTweener created manually will not function correctly.
# IP

Inherits: Object

Internet protocol (IP) support functions such as DNS resolution.

## Description

IP contains support functions for the Internet Protocol (IP). TCP/IP support is in different classes (see StreamPeerTCP and TCPServer). IP provides DNS hostname resolution support, both blocking and threaded.

## Methods

void | clear_cache(hostname: String = "")
void | erase_resolve_item(id: int)
PackedStringArray | get_local_addresses() const
Array[Dictionary] | get_local_interfaces() const
String | get_resolve_item_address(id: int) const
Array | get_resolve_item_addresses(id: int) const
ResolverStatus | get_resolve_item_status(id: int) const
String | resolve_hostname(host: String, ip_type: Type = 3)
PackedStringArray | resolve_hostname_addresses(host: String, ip_type: Type = 3)
int | resolve_hostname_queue_item(host: String, ip_type: Type = 3)

---

## Enumerations

enum ResolverStatus
ResolverStatus RESOLVER_STATUS_NONE = 0

DNS hostname resolver status: No status.

ResolverStatus RESOLVER_STATUS_WAITING = 1

DNS hostname resolver status: Waiting.

ResolverStatus RESOLVER_STATUS_DONE = 2

DNS hostname resolver status: Done.

ResolverStatus RESOLVER_STATUS_ERROR = 3

DNS hostname resolver status: Error.

---

enum Type
Type TYPE_NONE = 0

Address type: None.

Type TYPE_IPV4 = 1

Address type: Internet protocol version 4 (IPv4).

Type TYPE_IPV6 = 2

Address type: Internet protocol version 6 (IPv6).

Type TYPE_ANY = 3

Address type: Any.

---

## Constants

RESOLVER_MAX_QUERIES = 256 

Maximum number of concurrent DNS resolver queries allowed, RESOLVER_INVALID_ID is returned if exceeded.

RESOLVER_INVALID_ID = -1 

Invalid ID constant. Returned if RESOLVER_MAX_QUERIES is exceeded.

---

## Method Descriptions

void clear_cache(hostname: String = "") 

Removes all of a hostname's cached references. If no hostname is given, all cached IP addresses are removed.

---

void erase_resolve_item(id: int) 

Removes a given item id from the queue. This should be used to free a queue after it has completed to enable more queries to happen.

---

PackedStringArray get_local_addresses() const 

Returns all the user's current IPv4 and IPv6 addresses as an array.

---

Array[Dictionary] get_local_interfaces() const 

Returns all network adapters as an array.

Each adapter is a dictionary of the form:

```gdscript
{
    "index": "1", # Interface index.
    "name": "eth0", # Interface name.
    "friendly": "Ethernet One", # A friendly name (might be empty).
    "addresses": ["192.168.1.101"], # An array of IP addresses associated to this interface.
}
```

---

String get_resolve_item_address(id: int) const 

Returns a queued hostname's IP address, given its queue id. Returns an empty string on error or if resolution hasn't happened yet (see get_resolve_item_status()).

---

Array get_resolve_item_addresses(id: int) const 

Returns resolved addresses, or an empty array if an error happened or resolution didn't happen yet (see get_resolve_item_status()).

---

ResolverStatus get_resolve_item_status(id: int) const 

Returns a queued hostname's status as a ResolverStatus constant, given its queue id.

---

String resolve_hostname(host: String, ip_type: Type = 3) 

Returns a given hostname's IPv4 or IPv6 address when resolved (blocking-type method). The address type returned depends on the Type constant given as ip_type.

---

PackedStringArray resolve_hostname_addresses(host: String, ip_type: Type = 3) 

Resolves a given hostname in a blocking way. Addresses are returned as an Array of IPv4 or IPv6 addresses depending on ip_type.

---

int resolve_hostname_queue_item(host: String, ip_type: Type = 3) 

Creates a queue item to resolve a hostname to an IPv4 or IPv6 address depending on the Type constant given as ip_type. Returns the queue ID if successful, or RESOLVER_INVALID_ID on error.
# JavaClass

Inherits: RefCounted < Object

Represents a class from the Java Native Interface.

## Description

Represents a class from the Java Native Interface. It is returned from JavaClassWrapper.wrap().

Note: This class only works on Android. On any other platform, this class does nothing.

Note: This class is not to be confused with JavaScriptObject.

## Methods

String | get_java_class_name() const
Array[Dictionary] | get_java_method_list() const
JavaClass | get_java_parent_class() const
bool | has_java_method(method: StringName) const

---

## Method Descriptions

String get_java_class_name() const 

Returns the Java class name.

---

Array[Dictionary] get_java_method_list() const 

Returns the object's Java methods and their signatures as an Array of dictionaries, in the same format as Object.get_method_list().

---

JavaClass get_java_parent_class() const 

Returns a JavaClass representing the Java parent class of this class.

---

bool has_java_method(method: StringName) const 

Returns true if the given method name exists in the object's Java methods.
# JavaClassWrapper

Inherits: Object

Provides access to the Java Native Interface.

## Description

The JavaClassWrapper singleton provides a way for the Godot application to send and receive data through the Java Native Interface [https://developer.android.com/training/articles/perf-jni] (JNI).

Note: This singleton is only available in Android builds.

```gdscript
var LocalDateTime = JavaClassWrapper.wrap("java.time.LocalDateTime")
var DateTimeFormatter = JavaClassWrapper.wrap("java.time.format.DateTimeFormatter")
var datetime = LocalDateTime.now()
var formatter = DateTimeFormatter.ofPattern("dd-MM-yyyy HH:mm:ss")
print(datetime.format(formatter))
```

Warning: When calling Java methods, be sure to check get_exception() to check if the method threw an exception.

## Tutorials

- Integrating with Android APIs

## Methods

JavaObject | create_proxy(object: Object, interfaces: PackedStringArray)
JavaObject | create_sam_callback(sam_interface: String, callable: Callable)
JavaObject | get_exception()
JavaClass | wrap(name: String)

---

## Method Descriptions

JavaObject create_proxy(object: Object, interfaces: PackedStringArray) 

Creates a JavaObject implementing the given Java interfaces using the given Object as the implementation.

The object must contain methods signatures matching the methods signatures from the passed Java interfaces. Invoking methods from the Java interfaces will route to the matching object method.

```gdscript
class PrintProxy:
    func println(content: String) -> void:
        print(content)
var print_proxy = PrintProxy.new()
var printer_object = JavaClassWrapper.create_proxy(print_proxy, ["android.util.Printer"])
printer_object.println("Hello Godot World!")
```

Note: This method only works on Android. On every other platform, this method will always return null.

---

JavaObject create_sam_callback(sam_interface: String, callable: Callable) 

Creates a JavaObject implementing the Java Single Abstract Method (SAM) interface using the Godot Callable as the implementation.

The sam_interface must be a Java SAM interface, meaning it must only have a single abstract method to implement.

The callable must be able to handle the same parameter types as the SAM interface method, and must provide the same return type. The callable will be invoked as a callback, passing the arguments from the Java SAM interface method.

```gdscript
var cb = func (content: String) -> void:
    print(content)
var callback = JavaClassWrapper.create_sam_callback("android.util.Printer", cb)
callback.println("Hello Godot World!")
```

Note: This method only works on Android. On every other platform, this method will always return null.

---

JavaObject get_exception() 

Returns the Java exception from the last call into a Java class. If there was no exception, it will return null.

Note: This method only works on Android. On every other platform, this method will always return null.

---

JavaClass wrap(name: String) 

Wraps a class defined in Java, and returns it as a JavaClass Object type that Godot can interact with.

When wrapping inner (nested) classes, use $ instead of . to separate them. For example, JavaClassWrapper.wrap("android.view.WindowManager$LayoutParams") wraps the WindowManager.LayoutParams class.

Note: To invoke a constructor, call a method with the same name as the class. For example:

```gdscript
var Intent = JavaClassWrapper.wrap("android.content.Intent")
var intent = Intent.Intent()
```

Note: This method only works on Android. On every other platform, this method does nothing and returns an empty JavaClass.
# JavaObject

Inherits: RefCounted < Object

Represents an object from the Java Native Interface.

## Description

Represents an object from the Java Native Interface. It can be returned from Java methods called on JavaClass or other JavaObjects. See JavaClassWrapper for an example.

Note: This class only works on Android. On any other platform, this class does nothing.

Note: This class is not to be confused with JavaScriptObject.

## Methods

JavaClass | get_java_class() const
bool | has_java_method(method: StringName) const

---

## Method Descriptions

JavaClass get_java_class() const 

Returns the JavaClass that this object is an instance of.

---

bool has_java_method(method: StringName) const 

Returns true if the given method name exists in the object's Java methods.
# JavaScriptBridge

Inherits: Object

Singleton that connects the engine with the browser's JavaScript context in Web export.

## Description

The JavaScriptBridge singleton is implemented only in the Web export. It's used to access the browser's JavaScript context. This allows interaction with embedding pages or calling third-party JavaScript APIs.

Note: This singleton can be disabled at build-time to improve security. By default, the JavaScriptBridge singleton is enabled. Official export templates also have the JavaScriptBridge singleton enabled. See Compiling for the Web in the documentation for more information.

## Tutorials

- The JavaScriptBridge singleton

## Methods

JavaScriptObject | create_callback(callable: Callable)
Variant | create_object(object: String, ...) vararg
void | download_buffer(buffer: PackedByteArray, name: String, mime: String = "application/octet-stream")
Variant | eval(code: String, use_global_execution_context: bool = false)
void | force_fs_sync()
JavaScriptObject | get_interface(interface: String)
bool | is_js_buffer(javascript_object: JavaScriptObject)
PackedByteArray | js_buffer_to_packed_byte_array(javascript_buffer: JavaScriptObject)
bool | pwa_needs_update() const
Error | pwa_update()

---

## Signals

pwa_update_available() 

Emitted when an update for this progressive web app has been detected but is waiting to be activated because a previous version is active. See pwa_update() to force the update to take place immediately.

---

## Method Descriptions

JavaScriptObject create_callback(callable: Callable) 

Creates a reference to a Callable that can be used as a callback by JavaScript. The reference must be kept until the callback happens, or it won't be called at all. See JavaScriptObject for usage.

Note: The callback function must take exactly one Array argument, which is going to be the JavaScript arguments object [https://developer.mozilla.org/en-US/docs/Web/JavaScript/Reference/Functions/arguments] converted to an array.

---

Variant create_object(object: String, ...) vararg 

Creates a new JavaScript object using the new constructor. The object must a valid property of the JavaScript window. See JavaScriptObject for usage.

---

void download_buffer(buffer: PackedByteArray, name: String, mime: String = "application/octet-stream") 

Prompts the user to download a file containing the specified buffer. The file will have the given name and mime type.

Note: The browser may override the MIME type [https://en.wikipedia.org/wiki/Media_type] provided based on the file name's extension.

Note: Browsers might block the download if download_buffer() is not being called from a user interaction (e.g. button click).

Note: Browsers might ask the user for permission or block the download if multiple download requests are made in a quick succession.

---

Variant eval(code: String, use_global_execution_context: bool = false) 

Execute the string code as JavaScript code within the browser window. This is a call to the actual global JavaScript function eval().

If use_global_execution_context is true, the code will be evaluated in the global execution context. Otherwise, it is evaluated in the execution context of a function within the engine's runtime environment.

---

void force_fs_sync() 

Force synchronization of the persistent file system (when enabled).

Note: This is only useful for modules or extensions that can't use FileAccess to write files.

---

JavaScriptObject get_interface(interface: String) 

Returns an interface to a JavaScript object that can be used by scripts. The interface must be a valid property of the JavaScript window. The callback must accept a single Array argument, which will contain the JavaScript arguments. See JavaScriptObject for usage.

---

bool is_js_buffer(javascript_object: JavaScriptObject) 

Returns true if the given javascript_object is of type ArrayBuffer [https://developer.mozilla.org/en-US/docs/Web/JavaScript/Reference/Global_Objects/ArrayBuffer], DataView [https://developer.mozilla.org/en-US/docs/Web/JavaScript/Reference/Global_Objects/DataView], or one of the many typed array objects [https://developer.mozilla.org/en-US/docs/Web/JavaScript/Reference/Global_Objects/TypedArray].

---

PackedByteArray js_buffer_to_packed_byte_array(javascript_buffer: JavaScriptObject) 

Returns a copy of javascript_buffer's contents as a PackedByteArray. See also is_js_buffer().

---

bool pwa_needs_update() const 

Returns true if a new version of the progressive web app is waiting to be activated.

Note: Only relevant when exported as a Progressive Web App.

---

Error pwa_update() 

Performs the live update of the progressive web app. Forcing the new version to be installed and the page to be reloaded.

Note: Your application will be reloaded in all browser tabs.

Note: Only relevant when exported as a Progressive Web App and pwa_needs_update() returns true.
# JavaScriptObject

Inherits: RefCounted < Object

A wrapper class for web native JavaScript objects.

## Description

JavaScriptObject is used to interact with JavaScript objects retrieved or created via JavaScriptBridge.get_interface(), JavaScriptBridge.create_object(), or JavaScriptBridge.create_callback().

```gdscript
extends Node
var _my_js_callback = JavaScriptBridge.create_callback(myCallback) # This reference must be kept
var console = JavaScriptBridge.get_interface("console")
func _init():
    var buf = JavaScriptBridge.create_object("ArrayBuffer", 10) # new ArrayBuffer(10)
    print(buf) # Prints [JavaScriptObject:OBJECT_ID]
    var uint8arr = JavaScriptBridge.create_object("Uint8Array", buf) # new Uint8Array(buf)
    uint8arr[1] = 255
    prints(uint8arr[1], uint8arr.byteLength) # Prints "255 10"
    # Prints "Uint8Array(10) [ 0, 255, 0, 0, 0, 0, 0, 0, 0, 0 ]" in the browser's console.
    console.log(uint8arr)
    # Equivalent of JavaScriptBridge: Array.from(uint8arr).forEach(myCallback)
    JavaScriptBridge.get_interface("Array").from(uint8arr).forEach(_my_js_callback)
func myCallback(args):
    # Will be called with the parameters passed to the "forEach" callback
    # [0, 0, [JavaScriptObject:1173]]
    # [255, 1, [JavaScriptObject:1173]]
    # ...
    # [0, 9, [JavaScriptObject:1180]]
    print(args)
```

Note: Only available in the Web platform.
# JNISingleton

Inherits: Object

Singleton that connects the engine with Android plugins to interface with native Android code.

## Description

The JNISingleton is implemented only in the Android export. It's used to call methods and connect signals from an Android plugin written in Java or Kotlin. Methods and signals can be called and connected to the JNISingleton as if it is a Node. See Java Native Interface - Wikipedia [https://en.wikipedia.org/wiki/Java_Native_Interface] for more information.

## Tutorials

- Creating Android plugins

## Methods

bool | has_java_method(method: StringName) const

---

## Method Descriptions

bool has_java_method(method: StringName) const 

Returns true if the given method name exists in the JNISingleton's Java methods.
# JSONRPC

Inherits: Object

Inherited By: GDScriptLanguageProtocol

A helper to handle dictionaries which look like JSONRPC documents.

## Description

JSON-RPC [https://www.jsonrpc.org/] is a standard which wraps a method call in a JSON object. The object has a particular structure and identifies which method is called, the parameters to that function, and carries an ID to keep track of responses. This class implements that standard on top of Dictionary; you will have to convert between a Dictionary and JSON with other functions.

## Methods

Dictionary | make_notification(method: String, params: Variant)
Dictionary | make_request(method: String, params: Variant, id: Variant)
Dictionary | make_response(result: Variant, id: Variant)
Dictionary | make_response_error(code: int, message: String, id: Variant = null) const
Variant | process_action(action: Variant, recurse: bool = false)
String | process_string(action: String)
void | set_method(name: String, callback: Callable)

---

## Enumerations

enum ErrorCode
ErrorCode PARSE_ERROR = -32700

The request could not be parsed as it was not valid by JSON standard (JSON.parse() failed).

ErrorCode INVALID_REQUEST = -32600

A method call was requested but the request's format is not valid.

ErrorCode METHOD_NOT_FOUND = -32601

A method call was requested but no function of that name existed in the JSONRPC subclass.

ErrorCode INVALID_PARAMS = -32602

A method call was requested but the given method parameters are not valid. Not used by the built-in JSONRPC.

ErrorCode INTERNAL_ERROR = -32603

An internal error occurred while processing the request. Not used by the built-in JSONRPC.

---

## Method Descriptions

Dictionary make_notification(method: String, params: Variant) 

Returns a dictionary in the form of a JSON-RPC notification. Notifications are one-shot messages which do not expect a response.

- method: Name of the method being called.
- params: An array or dictionary of parameters being passed to the method.

---

Dictionary make_request(method: String, params: Variant, id: Variant) 

Returns a dictionary in the form of a JSON-RPC request. Requests are sent to a server with the expectation of a response. The ID field is used for the server to specify which exact request it is responding to.

- method: Name of the method being called.
- params: An array or dictionary of parameters being passed to the method.
- id: Uniquely identifies this request. The server is expected to send a response with the same ID.

---

Dictionary make_response(result: Variant, id: Variant) 

When a server has received and processed a request, it is expected to send a response. If you did not want a response then you need to have sent a Notification instead.

- result: The return value of the function which was called.
- id: The ID of the request this response is targeted to.

---

Dictionary make_response_error(code: int, message: String, id: Variant = null) const 

Creates a response which indicates a previous reply has failed in some way.

- code: The error code corresponding to what kind of error this is. See the ErrorCode constants.
- message: A custom message about this error.
- id: The request this error is a response to.

---

Variant process_action(action: Variant, recurse: bool = false) 

Given a Dictionary which takes the form of a JSON-RPC request: unpack the request and run it. Methods are resolved by looking at the field called "method" and looking for an equivalently named function in the JSONRPC object. If one is found that method is called.

To add new supported methods extend the JSONRPC class and call process_action() on your subclass.

action: The action to be run, as a Dictionary in the form of a JSON-RPC request or notification.

---

String process_string(action: String) 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

void set_method(name: String, callback: Callable) 

Registers a callback for the given method name.

- name: The name that clients can use to access the callback.
- callback: The callback which will handle the specified method.
# KinematicCollision2D

Inherits: RefCounted < Object

Holds collision data from the movement of a PhysicsBody2D.

## Description

Holds collision data from the movement of a PhysicsBody2D, usually from PhysicsBody2D.move_and_collide(). When a PhysicsBody2D is moved, it stops if it detects a collision with another body. If a collision is detected, a KinematicCollision2D object is returned.

The collision data includes the colliding object, the remaining motion, and the collision position. This data can be used to determine a custom response to the collision.

## Methods

float | get_angle(up_direction: Vector2 = Vector2(0, -1)) const
Object | get_collider() const
int | get_collider_id() const
RID | get_collider_rid() const
Object | get_collider_shape() const
int | get_collider_shape_index() const
Vector2 | get_collider_velocity() const
float | get_depth() const
Object | get_local_shape() const
Vector2 | get_normal() const
Vector2 | get_position() const
Vector2 | get_remainder() const
Vector2 | get_travel() const

---

## Method Descriptions

float get_angle(up_direction: Vector2 = Vector2(0, -1)) const 

Returns the collision angle according to up_direction, which is Vector2.UP by default. This value is always positive.

---

Object get_collider() const 

Returns the colliding body's attached Object.

---

int get_collider_id() const 

Returns the unique instance ID of the colliding body's attached Object. See Object.get_instance_id().

---

RID get_collider_rid() const 

Returns the colliding body's RID used by the PhysicsServer2D.

---

Object get_collider_shape() const 

Returns the colliding body's shape.

---

int get_collider_shape_index() const 

Returns the colliding body's shape index. See CollisionObject2D.

---

Vector2 get_collider_velocity() const 

Returns the colliding body's velocity.

---

float get_depth() const 

Returns the colliding body's length of overlap along the collision normal.

---

Object get_local_shape() const 

Returns the moving object's colliding shape.

---

Vector2 get_normal() const 

Returns the colliding body's shape's normal at the point of collision.

---

Vector2 get_position() const 

Returns the point of collision in global coordinates.

---

Vector2 get_remainder() const 

Returns the moving object's remaining movement vector.

---

Vector2 get_travel() const 

Returns the moving object's travel before collision.
# KinematicCollision3D

Inherits: RefCounted < Object

Holds collision data from the movement of a PhysicsBody3D.

## Description

Holds collision data from the movement of a PhysicsBody3D, usually from PhysicsBody3D.move_and_collide(). When a PhysicsBody3D is moved, it stops if it detects a collision with another body. If a collision is detected, a KinematicCollision3D object is returned.

The collision data includes the colliding object, the remaining motion, and the collision position. This data can be used to determine a custom response to the collision.

## Methods

float | get_angle(collision_index: int = 0, up_direction: Vector3 = Vector3(0, 1, 0)) const
Object | get_collider(collision_index: int = 0) const
int | get_collider_id(collision_index: int = 0) const
RID | get_collider_rid(collision_index: int = 0) const
Object | get_collider_shape(collision_index: int = 0) const
int | get_collider_shape_index(collision_index: int = 0) const
Vector3 | get_collider_velocity(collision_index: int = 0) const
int | get_collision_count() const
float | get_depth() const
Object | get_local_shape(collision_index: int = 0) const
Vector3 | get_normal(collision_index: int = 0) const
Vector3 | get_position(collision_index: int = 0) const
Vector3 | get_remainder() const
Vector3 | get_travel() const

---

## Method Descriptions

float get_angle(collision_index: int = 0, up_direction: Vector3 = Vector3(0, 1, 0)) const 

Returns the collision angle according to up_direction, which is Vector3.UP by default. This value is always positive.

---

Object get_collider(collision_index: int = 0) const 

Returns the colliding body's attached Object given a collision index (the deepest collision by default).

---

int get_collider_id(collision_index: int = 0) const 

Returns the unique instance ID of the colliding body's attached Object given a collision index (the deepest collision by default). See Object.get_instance_id().

---

RID get_collider_rid(collision_index: int = 0) const 

Returns the colliding body's RID used by the PhysicsServer3D given a collision index (the deepest collision by default).

---

Object get_collider_shape(collision_index: int = 0) const 

Returns the colliding body's shape given a collision index (the deepest collision by default).

---

int get_collider_shape_index(collision_index: int = 0) const 

Returns the colliding body's shape index given a collision index (the deepest collision by default). See CollisionObject3D.

---

Vector3 get_collider_velocity(collision_index: int = 0) const 

Returns the colliding body's velocity given a collision index (the deepest collision by default).

---

int get_collision_count() const 

Returns the number of detected collisions.

---

float get_depth() const 

Returns the colliding body's length of overlap along the collision normal.

---

Object get_local_shape(collision_index: int = 0) const 

Returns the moving object's colliding shape given a collision index (the deepest collision by default).

---

Vector3 get_normal(collision_index: int = 0) const 

Returns the colliding body's shape's normal at the point of collision given a collision index (the deepest collision by default).

---

Vector3 get_position(collision_index: int = 0) const 

Returns the point of collision in global coordinates given a collision index (the deepest collision by default).

---

Vector3 get_remainder() const 

Returns the moving object's remaining movement vector.

---

Vector3 get_travel() const 

Returns the moving object's travel before collision.
# Lightmapper

Inherits: RefCounted < Object

Inherited By: LightmapperRD

Abstract class extended by lightmappers, for use in LightmapGI.

## Description

This class should be extended by custom lightmapper classes. Lightmappers can then be used with LightmapGI to provide fast baked global illumination in 3D.

Godot contains a built-in GPU-based lightmapper LightmapperRD that uses compute shaders, but custom lightmappers can be implemented by C++ modules.
# LightmapperRD

Inherits: Lightmapper < RefCounted < Object

The built-in GPU-based lightmapper for use with LightmapGI.

## Description

LightmapperRD ("RD" stands for RenderingDevice) is the built-in GPU-based lightmapper for use with LightmapGI. On most dedicated GPUs, it can bake lightmaps much faster than most CPU-based lightmappers. LightmapperRD uses compute shaders to bake lightmaps, so it does not require CUDA or OpenCL libraries to be installed to be usable.

Note: This lightmapper requires the GPU to support the RenderingDevice backend (Forward+ and Mobile renderers). When using the Compatibility renderer, baking will use a temporary RenderingDevice. Support for RenderingDevice is not required to render lightmaps that were already baked beforehand.
# Logger

Inherits: RefCounted < Object

Custom logger to receive messages from the internal error/warning stream.

## Description

Custom logger to receive messages from the internal error/warning stream. Loggers are registered via OS.add_logger().

## Tutorials

- Logging

## Methods

void | _log_error(function: String, file: String, line: int, code: String, rationale: String, editor_notify: bool, error_type: int, script_backtraces: Array[ScriptBacktrace]) virtual
void | _log_message(message: String, error: bool) virtual

---

## Enumerations

enum ErrorType
ErrorType ERROR_TYPE_ERROR = 0

The message received is an error.

ErrorType ERROR_TYPE_WARNING = 1

The message received is a warning.

ErrorType ERROR_TYPE_SCRIPT = 2

The message received is a script error.

ErrorType ERROR_TYPE_SHADER = 3

The message received is a shader error.

---

## Method Descriptions

void _log_error(function: String, file: String, line: int, code: String, rationale: String, editor_notify: bool, error_type: int, script_backtraces: Array[ScriptBacktrace]) virtual 

Called when an error is logged. The error provides the function, file, and line that it originated from, as well as either the code that generated the error or a rationale.

The type of error provided by error_type is described in the ErrorType enumeration.

Additionally, script_backtraces provides backtraces for each of the script languages. These will only contain stack frames in editor builds and debug builds by default. To enable them for release builds as well, you need to enable ProjectSettings.debug/settings/gdscript/always_track_call_stacks.

Warning: This method will be called from threads other than the main thread, possibly at the same time, so you will need to have some kind of thread-safety in your implementation of it, like a Mutex.

Note: script_backtraces will not contain any captured variables, due to its prohibitively high cost. To get those, you will need to capture the backtraces yourself, from within the Logger virtual methods, using Engine.capture_script_backtraces().

Note: Logging errors from this method using functions like @GlobalScope.push_error() or @GlobalScope.push_warning() is not supported, as it could cause infinite recursion. These errors will only show up in the console output.

---

void _log_message(message: String, error: bool) virtual 

Called when a message is logged. If error is true, then this message was meant to be sent to stderr.

Warning: This method will be called from threads other than the main thread, possibly at the same time, so you will need to have some kind of thread-safety in your implementation of it, like a Mutex.

Note: Logging another message from this method using functions like @GlobalScope.print() is not supported, as it could cause infinite recursion. These messages will only show up in the console output.
# MainLoop

Inherits: Object

Inherited By: SceneTree

Abstract base class for the game's main loop.

## Description

MainLoop is the abstract base class for a Godot project's game loop. It is inherited by SceneTree, which is the default game loop implementation used in Godot projects, though it is also possible to write and use one's own MainLoop subclass instead of the scene tree.

Upon the application start, a MainLoop implementation must be provided to the OS; otherwise, the application will exit. This happens automatically (and a SceneTree is created) unless a MainLoop Script is provided from the command line (with e.g. godot -s my_loop.gd) or the ProjectSettings.application/run/main_loop_type project setting is overwritten.

Here is an example script implementing a simple MainLoop:

```
class_name CustomMainLoop
extends MainLoop
var time_elapsed = 0
func _initialize():
    print("Initialized:")
    print("  Starting time: %s" % str(time_elapsed))
func _process(delta):
    time_elapsed += delta
    # Return true to end the main loop.
    return Input.get_mouse_button_mask() != 0 || Input.is_key_pressed(KEY_ESCAPE)
func _finalize():
    print("Finalized:")
    print("  End time: %s" % str(time_elapsed))
```

```
using Godot;
[GlobalClass]
public partial class CustomMainLoop : MainLoop
{
    private double _timeElapsed = 0;
    public override void _Initialize()
    {
        GD.Print("Initialized:");
        GD.Print($"  Starting Time: {_timeElapsed}");
    }
    public override bool _Process(double delta)
    {
        _timeElapsed += delta;
        // Return true to end the main loop.
        return Input.GetMouseButtonMask() != 0 || Input.IsKeyPressed(Key.Escape);
    }
    private void _Finalize()
    {
        GD.Print("Finalized:");
        GD.Print($"  End Time: {_timeElapsed}");
    }
}
```

## Methods

void | _finalize() virtual
void | _initialize() virtual
bool | _physics_process(delta: float) virtual
bool | _process(delta: float) virtual

---

## Signals

on_request_permissions_result(permission: String, granted: bool) 

Emitted when a user responds to a permission request.

---

## Constants

NOTIFICATION_OS_MEMORY_WARNING = 2009 

Notification received from the OS when the application is exceeding its allocated memory.

Specific to the iOS platform.

NOTIFICATION_TRANSLATION_CHANGED = 2010 

Notification received when translations may have changed. Can be triggered by the user changing the locale. Can be used to respond to language changes, for example to change the UI strings on the fly. Useful when working with the built-in translation support, like Object.tr().

NOTIFICATION_WM_ABOUT = 2011 

Notification received from the OS when a request for "About" information is sent.

Specific to the macOS platform.

NOTIFICATION_CRASH = 2012 

Notification received from Godot's crash handler when the engine is about to crash.

Implemented on desktop platforms if the crash handler is enabled.

NOTIFICATION_OS_IME_UPDATE = 2013 

Notification received from the OS when an update of the Input Method Engine occurs (e.g. change of IME cursor position or composition string).

Implemented on desktop and web platforms.

NOTIFICATION_APPLICATION_RESUMED = 2014 

Notification received from the OS when the application is resumed.

Specific to the Android and iOS platforms.

NOTIFICATION_APPLICATION_PAUSED = 2015 

Notification received from the OS when the application is paused.

Specific to the Android and iOS platforms.

Note: On iOS, you only have approximately 5 seconds to finish a task started by this signal. If you go over this allotment, iOS will kill the app instead of pausing it.

NOTIFICATION_APPLICATION_FOCUS_IN = 2016 

Notification received from the OS when the application is focused, i.e. when changing the focus from the OS desktop or a thirdparty application to any open window of the Godot instance.

Implemented on desktop and mobile platforms.

NOTIFICATION_APPLICATION_FOCUS_OUT = 2017 

Notification received from the OS when the application is defocused, i.e. when changing the focus from any open window of the Godot instance to the OS desktop or a thirdparty application.

Implemented on desktop and mobile platforms.

NOTIFICATION_TEXT_SERVER_CHANGED = 2018 

Notification received when text server is changed.

NOTIFICATION_APPLICATION_PIP_MODE_ENTERED = 2019 

Notification received when the application enters picture-in-picture mode.

NOTIFICATION_APPLICATION_PIP_MODE_EXITED = 2020 

Notification received when the application exits picture-in-picture mode.

---

## Method Descriptions

void _finalize() virtual 

Called before the program exits.

---

void _initialize() virtual 

Called once during initialization.

---

bool _physics_process(delta: float) virtual 

Called each physics tick. delta is the logical time between physics ticks in seconds and is equal to Engine.time_scale / Engine.physics_ticks_per_second. Equivalent to Node._physics_process().

If implemented, the method must return a boolean value. true ends the main loop, while false lets it proceed to the next step.

Note: _physics_process() may be called up to Engine.max_physics_steps_per_frame times per (idle) frame. This step limit may be reached when the engine is suffering performance issues.

Note: Accumulated delta may diverge from real world seconds.

---

bool _process(delta: float) virtual 

Called on each idle frame, prior to rendering, and after physics ticks have been processed. delta is the time between frames in seconds. Equivalent to Node._process().

If implemented, the method must return a boolean value. true ends the main loop, while false lets it proceed to the next frame.

Note: When the engine is struggling and the frame rate is lowered, delta will increase. When delta is increased, it's capped at a maximum of Engine.time_scale * Engine.max_physics_steps_per_frame / Engine.physics_ticks_per_second. As a result, accumulated delta may not represent real world time.

Note: When --fixed-fps is enabled or the engine is running in Movie Maker mode (see MovieWriter), process delta will always be the same for every frame, regardless of how much time the frame took to render.

Note: Frame delta may be post-processed by OS.delta_smoothing if this is enabled for the project.
# Marshalls

Inherits: Object

Data transformation (marshaling) and encoding helpers.

## Description

Provides data transformation and encoding utility functions.

## Methods

PackedByteArray | base64_to_raw(base64_str: String)
String | base64_to_utf8(base64_str: String)
Variant | base64_to_variant(base64_str: String, allow_objects: bool = false)
String | raw_to_base64(array: PackedByteArray)
String | utf8_to_base64(utf8_str: String)
String | variant_to_base64(variant: Variant, full_objects: bool = false)

---

## Method Descriptions

PackedByteArray base64_to_raw(base64_str: String) 

Returns a decoded PackedByteArray corresponding to the Base64-encoded string base64_str.

---

String base64_to_utf8(base64_str: String) 

Returns a decoded string corresponding to the Base64-encoded string base64_str.

---

Variant base64_to_variant(base64_str: String, allow_objects: bool = false) 

Returns a decoded Variant corresponding to the Base64-encoded string base64_str. If allow_objects is true, decoding objects is allowed.

Internally, this uses the same decoding mechanism as the @GlobalScope.bytes_to_var() method.

Warning: Deserialized objects can contain code which gets executed. Do not use this option if the serialized object comes from untrusted sources to avoid potential security threats such as remote code execution.

---

String raw_to_base64(array: PackedByteArray) 

Returns a Base64-encoded string of a given PackedByteArray.

---

String utf8_to_base64(utf8_str: String) 

Returns a Base64-encoded string of the UTF-8 string utf8_str.

---

String variant_to_base64(variant: Variant, full_objects: bool = false) 

Returns a Base64-encoded string of the Variant variant. If full_objects is true, encoding objects is allowed (and can potentially include code).

Internally, this uses the same encoding mechanism as the @GlobalScope.var_to_bytes() method.
# MeshConvexDecompositionSettings

Inherits: RefCounted < Object

Parameters to be used with a Mesh convex decomposition operation.

## Description

Parameters to be used with a Mesh convex decomposition operation.

## Properties

bool | convex_hull_approximation | true
int | convex_hull_downsampling | 4
float | max_concavity | 1.0
int | max_convex_hulls | 1
int | max_num_vertices_per_convex_hull | 32
float | min_volume_per_convex_hull | 0.0001
Mode | mode | 0
bool | normalize_mesh | false
int | plane_downsampling | 4
bool | project_hull_vertices | true
int | resolution | 10000
float | revolution_axes_clipping_bias | 0.05
float | symmetry_planes_clipping_bias | 0.05

---

## Enumerations

enum Mode
Mode CONVEX_DECOMPOSITION_MODE_VOXEL = 0

Constant for voxel-based approximate convex decomposition.

Mode CONVEX_DECOMPOSITION_MODE_TETRAHEDRON = 1

Constant for tetrahedron-based approximate convex decomposition.

---

## Property Descriptions

bool convex_hull_approximation = true 

- void set_convex_hull_approximation(value: bool)
- bool get_convex_hull_approximation()

If true, uses approximation for computing convex hulls.

---

int convex_hull_downsampling = 4 

- void set_convex_hull_downsampling(value: int)
- int get_convex_hull_downsampling()

Controls the precision of the convex-hull generation process during the clipping plane selection stage. Ranges from 1 to 16.

---

float max_concavity = 1.0 

- void set_max_concavity(value: float)
- float get_max_concavity()

Maximum concavity. Ranges from 0.0 to 1.0.

---

int max_convex_hulls = 1 

- void set_max_convex_hulls(value: int)
- int get_max_convex_hulls()

The maximum number of convex hulls to produce from the merge operation.

---

int max_num_vertices_per_convex_hull = 32 

- void set_max_num_vertices_per_convex_hull(value: int)
- int get_max_num_vertices_per_convex_hull()

Controls the maximum number of triangles per convex-hull. Ranges from 4 to 1024.

---

float min_volume_per_convex_hull = 0.0001 

- void set_min_volume_per_convex_hull(value: float)
- float get_min_volume_per_convex_hull()

Controls the adaptive sampling of the generated convex-hulls. Ranges from 0.0 to 0.01.

---

Mode mode = 0 

- void set_mode(value: Mode)
- Mode get_mode()

Mode for the approximate convex decomposition.

---

bool normalize_mesh = false 

- void set_normalize_mesh(value: bool)
- bool get_normalize_mesh()

If true, normalizes the mesh before applying the convex decomposition.

---

int plane_downsampling = 4 

- void set_plane_downsampling(value: int)
- int get_plane_downsampling()

Controls the granularity of the search for the "best" clipping plane. Ranges from 1 to 16.

---

bool project_hull_vertices = true 

- void set_project_hull_vertices(value: bool)
- bool get_project_hull_vertices()

If true, projects output convex hull vertices onto the original source mesh to increase floating-point accuracy of the results.

---

int resolution = 10000 

- void set_resolution(value: int)
- int get_resolution()

Maximum number of voxels generated during the voxelization stage.

---

float revolution_axes_clipping_bias = 0.05 

- void set_revolution_axes_clipping_bias(value: float)
- float get_revolution_axes_clipping_bias()

Controls the bias toward clipping along revolution axes. Ranges from 0.0 to 1.0.

---

float symmetry_planes_clipping_bias = 0.05 

- void set_symmetry_planes_clipping_bias(value: float)
- float get_symmetry_planes_clipping_bias()

Controls the bias toward clipping along symmetry planes. Ranges from 0.0 to 1.0.
# MeshDataTool

Inherits: RefCounted < Object

Helper tool to access and edit Mesh data.

## Description

MeshDataTool provides access to individual vertices in a Mesh. It allows users to read and edit vertex data of meshes. It also creates an array of faces and edges.

To use MeshDataTool, load a mesh with create_from_surface(). When you are finished editing the data commit the data to a mesh with commit_to_surface().

Below is an example of how MeshDataTool may be used.

```
var mesh = ArrayMesh.new()
mesh.add_surface_from_arrays(Mesh.PRIMITIVE_TRIANGLES, BoxMesh.new().get_mesh_arrays())
var mdt = MeshDataTool.new()
mdt.create_from_surface(mesh, 0)
for i in range(mdt.get_vertex_count()):
    var vertex = mdt.get_vertex(i)
    # In this example we extend the mesh by one unit, which results in separated faces as it is flat shaded.
    vertex += mdt.get_vertex_normal(i)
    # Save your change.
    mdt.set_vertex(i, vertex)
mesh.clear_surfaces()
mdt.commit_to_surface(mesh)
var mi = MeshInstance.new()
mi.mesh = mesh
add_child(mi)
```

```
var mesh = new ArrayMesh();
mesh.AddSurfaceFromArrays(Mesh.PrimitiveType.Triangles, new BoxMesh().GetMeshArrays());
var mdt = new MeshDataTool();
mdt.CreateFromSurface(mesh, 0);
for (var i = 0; i < mdt.GetVertexCount(); i++)
{
    Vector3 vertex = mdt.GetVertex(i);
    // In this example we extend the mesh by one unit, which results in separated faces as it is flat shaded.
    vertex += mdt.GetVertexNormal(i);
    // Save your change.
    mdt.SetVertex(i, vertex);
}
mesh.ClearSurfaces();
mdt.CommitToSurface(mesh);
var mi = new MeshInstance();
mi.Mesh = mesh;
AddChild(mi);
```

See also ArrayMesh, ImmediateMesh and SurfaceTool for procedural geometry generation.

Note: Godot uses clockwise winding order [https://learnopengl.com/Advanced-OpenGL/Face-culling] for front faces of triangle primitive modes.

## Tutorials

- Using the MeshDataTool

## Methods

void | clear()
Error | commit_to_surface(mesh: ArrayMesh, compression_flags: int = 0)
Error | create_from_surface(mesh: ArrayMesh, surface: int)
int | get_edge_count() const
PackedInt32Array | get_edge_faces(idx: int) const
Variant | get_edge_meta(idx: int) const
int | get_edge_vertex(idx: int, vertex: int) const
int | get_face_count() const
int | get_face_edge(idx: int, edge: int) const
Variant | get_face_meta(idx: int) const
Vector3 | get_face_normal(idx: int) const
int | get_face_vertex(idx: int, vertex: int) const
int | get_format() const
Material | get_material() const
Vector3 | get_vertex(idx: int) const
PackedInt32Array | get_vertex_bones(idx: int) const
Color | get_vertex_color(idx: int) const
int | get_vertex_count() const
PackedInt32Array | get_vertex_edges(idx: int) const
PackedInt32Array | get_vertex_faces(idx: int) const
Variant | get_vertex_meta(idx: int) const
Vector3 | get_vertex_normal(idx: int) const
Plane | get_vertex_tangent(idx: int) const
Vector2 | get_vertex_uv(idx: int) const
Vector2 | get_vertex_uv2(idx: int) const
PackedFloat32Array | get_vertex_weights(idx: int) const
void | set_edge_meta(idx: int, meta: Variant)
void | set_face_meta(idx: int, meta: Variant)
void | set_material(material: Material)
void | set_vertex(idx: int, vertex: Vector3)
void | set_vertex_bones(idx: int, bones: PackedInt32Array)
void | set_vertex_color(idx: int, color: Color)
void | set_vertex_meta(idx: int, meta: Variant)
void | set_vertex_normal(idx: int, normal: Vector3)
void | set_vertex_tangent(idx: int, tangent: Plane)
void | set_vertex_uv(idx: int, uv: Vector2)
void | set_vertex_uv2(idx: int, uv2: Vector2)
void | set_vertex_weights(idx: int, weights: PackedFloat32Array)

---

## Method Descriptions

void clear() 

Clears all data currently in MeshDataTool.

---

Error commit_to_surface(mesh: ArrayMesh, compression_flags: int = 0) 

Adds a new surface to specified Mesh with edited data.

---

Error create_from_surface(mesh: ArrayMesh, surface: int) 

Uses specified surface of given Mesh to populate data for MeshDataTool.

Requires Mesh with primitive type Mesh.PRIMITIVE_TRIANGLES.

---

int get_edge_count() const 

Returns the number of edges in this Mesh.

---

PackedInt32Array get_edge_faces(idx: int) const 

Returns array of faces that touch given edge.

---

Variant get_edge_meta(idx: int) const 

Returns meta information assigned to given edge.

---

int get_edge_vertex(idx: int, vertex: int) const 

Returns the index of the specified vertex connected to the edge at index idx.

vertex can only be 0 or 1, as edges are composed of two vertices.

---

int get_face_count() const 

Returns the number of faces in this Mesh.

---

int get_face_edge(idx: int, edge: int) const 

Returns the edge associated with the face at index idx.

edge argument must be either 0, 1, or 2 because a face only has three edges.

---

Variant get_face_meta(idx: int) const 

Returns the metadata associated with the given face.

---

Vector3 get_face_normal(idx: int) const 

Calculates and returns the face normal of the given face.

---

int get_face_vertex(idx: int, vertex: int) const 

Returns the specified vertex index of the given face.

vertex must be either 0, 1, or 2 because faces contain three vertices.

```
var index = mesh_data_tool.get_face_vertex(0, 1) # Gets the index of the second vertex of the first face.
var position = mesh_data_tool.get_vertex(index)
var normal = mesh_data_tool.get_vertex_normal(index)
```

```
int index = meshDataTool.GetFaceVertex(0, 1); // Gets the index of the second vertex of the first face.
Vector3 position = meshDataTool.GetVertex(index);
Vector3 normal = meshDataTool.GetVertexNormal(index);
```

---

int get_format() const 

Returns the Mesh's format as a combination of the ArrayFormat flags. For example, a mesh containing both vertices and normals would return a format of 3 because Mesh.ARRAY_FORMAT_VERTEX is 1 and Mesh.ARRAY_FORMAT_NORMAL is 2.

---

Material get_material() const 

Returns the material assigned to the Mesh.

---

Vector3 get_vertex(idx: int) const 

Returns the position of the given vertex.

---

PackedInt32Array get_vertex_bones(idx: int) const 

Returns the bones of the given vertex.

---

Color get_vertex_color(idx: int) const 

Returns the color of the given vertex.

---

int get_vertex_count() const 

Returns the total number of vertices in Mesh.

---

PackedInt32Array get_vertex_edges(idx: int) const 

Returns an array of edges that share the given vertex.

---

PackedInt32Array get_vertex_faces(idx: int) const 

Returns an array of faces that share the given vertex.

---

Variant get_vertex_meta(idx: int) const 

Returns the metadata associated with the given vertex.

---

Vector3 get_vertex_normal(idx: int) const 

Returns the normal of the given vertex.

---

Plane get_vertex_tangent(idx: int) const 

Returns the tangent of the given vertex.

---

Vector2 get_vertex_uv(idx: int) const 

Returns the UV of the given vertex.

---

Vector2 get_vertex_uv2(idx: int) const 

Returns the UV2 of the given vertex.

---

PackedFloat32Array get_vertex_weights(idx: int) const 

Returns bone weights of the given vertex.

---

void set_edge_meta(idx: int, meta: Variant) 

Sets the metadata of the given edge.

---

void set_face_meta(idx: int, meta: Variant) 

Sets the metadata of the given face.

---

void set_material(material: Material) 

Sets the material to be used by newly-constructed Mesh.

---

void set_vertex(idx: int, vertex: Vector3) 

Sets the position of the given vertex.

---

void set_vertex_bones(idx: int, bones: PackedInt32Array) 

Sets the bones of the given vertex.

---

void set_vertex_color(idx: int, color: Color) 

Sets the color of the given vertex.

---

void set_vertex_meta(idx: int, meta: Variant) 

Sets the metadata associated with the given vertex.

---

void set_vertex_normal(idx: int, normal: Vector3) 

Sets the normal of the given vertex.

---

void set_vertex_tangent(idx: int, tangent: Plane) 

Sets the tangent of the given vertex.

Note: Even though tangent is a Plane, it does not directly represent the tangent plane. Its Plane.x, Plane.y, and Plane.z represent the tangent vector and Plane.d should be either -1 or 1. See also Mesh.ARRAY_TANGENT.

---

void set_vertex_uv(idx: int, uv: Vector2) 

Sets the UV of the given vertex.

---

void set_vertex_uv2(idx: int, uv2: Vector2) 

Sets the UV2 of the given vertex.

---

void set_vertex_weights(idx: int, weights: PackedFloat32Array) 

Sets the bone weights of the given vertex.
# MethodTweener

Inherits: Tweener < RefCounted < Object

Interpolates an abstract value and supplies it to a method called over time.

## Description

MethodTweener is similar to a combination of CallbackTweener and PropertyTweener. It calls a method providing an interpolated value as a parameter. See Tween.tween_method() for more usage information.

The tweener will finish automatically if the callback's target object is freed.

Note: Tween.tween_method() is the only correct way to create MethodTweener. Any MethodTweener created manually will not function correctly.

## Methods

MethodTweener | set_delay(delay: float)
MethodTweener | set_ease(ease: EaseType)
MethodTweener | set_trans(trans: TransitionType)

---

## Method Descriptions

MethodTweener set_delay(delay: float) 

Sets the time in seconds after which the MethodTweener will start interpolating. By default there's no delay.

---

MethodTweener set_ease(ease: EaseType) 

Sets the type of used easing from EaseType. If not set, the default easing is used from the Tween that contains this Tweener.

---

MethodTweener set_trans(trans: TransitionType) 

Sets the type of used transition from TransitionType. If not set, the default transition is used from the Tween that contains this Tweener.
# MobileVRInterface

Inherits: XRInterface < RefCounted < Object

Generic mobile VR implementation.

## Description

This is a generic mobile VR implementation where you need to provide details about the phone and HMD used. It does not rely on any existing framework. This is the most basic interface we have. For the best effect, you need a mobile phone with a gyroscope and accelerometer.

Note that even though there is no positional tracking, the camera will assume the headset is at a height of 1.85 meters. You can change this by setting eye_height.

You can initialize this interface as follows:

```gdscript
var interface = XRServer.find_interface("Native mobile")
if interface and interface.initialize():
    get_viewport().use_xr = true
```

Note: For Android, ProjectSettings.input_devices/sensors/enable_accelerometer, ProjectSettings.input_devices/sensors/enable_gravity, ProjectSettings.input_devices/sensors/enable_gyroscope and ProjectSettings.input_devices/sensors/enable_magnetometer must be enabled.

## Properties

float | display_to_lens | 4.0
float | display_width | 14.5
float | eye_height | 1.85
float | iod | 6.0
float | k1 | 0.215
float | k2 | 0.215
Rect2 | offset_rect | Rect2(0, 0, 1, 1)
float | oversample | 1.5
float | vrs_min_radius | 20.0
float | vrs_strength | 1.0
PlayAreaMode | xr_play_area_mode | 1 (overrides XRInterface)

---

## Property Descriptions

float display_to_lens = 4.0 

- void set_display_to_lens(value: float)
- float get_display_to_lens()

The distance between the display and the lenses inside of the device in centimeters.

---

float display_width = 14.5 

- void set_display_width(value: float)
- float get_display_width()

The width of the display in centimeters.

---

float eye_height = 1.85 

- void set_eye_height(value: float)
- float get_eye_height()

The height at which the camera is placed in relation to the ground (i.e. XROrigin3D node).

---

float iod = 6.0 

- void set_iod(value: float)
- float get_iod()

The interocular distance, also known as the interpupillary distance. The distance between the pupils of the left and right eye.

---

float k1 = 0.215 

- void set_k1(value: float)
- float get_k1()

The k1 lens factor is one of the two constants that define the strength of the lens used and directly influences the lens distortion effect.

---

float k2 = 0.215 

- void set_k2(value: float)
- float get_k2()

The k2 lens factor, see k1.

---

Rect2 offset_rect = Rect2(0, 0, 1, 1) 

- void set_offset_rect(value: Rect2)
- Rect2 get_offset_rect()

Set the offset rect relative to the area being rendered. A length of 1 represents the whole rendering area on that axis.

---

float oversample = 1.5 

- void set_oversample(value: float)
- float get_oversample()

The oversample setting. Because of the lens distortion we have to render our buffers at a higher resolution then the screen can natively handle. A value between 1.5 and 2.0 often provides good results but at the cost of performance.

---

float vrs_min_radius = 20.0 

- void set_vrs_min_radius(value: float)
- float get_vrs_min_radius()

The minimum radius around the focal point where full quality is guaranteed if VRS is used as a percentage of screen size.

Note: Mobile and Forward+ renderers only. Requires Viewport.vrs_mode to be set to Viewport.VRS_XR.

---

float vrs_strength = 1.0 

- void set_vrs_strength(value: float)
- float get_vrs_strength()

The strength used to calculate the VRS density map. The greater this value, the more noticeable VRS is. This improves performance at the cost of quality.

Note: Mobile and Forward+ renderers only. Requires Viewport.vrs_mode to be set to Viewport.VRS_XR.
# MovieWriter

Inherits: Object

Abstract class for non-real-time video recording encoders.

## Description

Godot can record videos with non-real-time simulation. Like the --fixed-fps command line argument, this forces the reported delta in Node._process() functions to be identical across frames, regardless of how long it actually took to render the frame. This can be used to record high-quality videos with perfect frame pacing regardless of your hardware's capabilities.

Godot has 3 built-in MovieWriters:

- OGV container with Theora for video and Vorbis for audio (.ogv file extension). Lossy compression, medium file sizes, fast encoding. The lossy compression quality can be adjusted by changing ProjectSettings.editor/movie_writer/video_quality and ProjectSettings.editor/movie_writer/ogv/audio_quality. The resulting file can be viewed in Godot with VideoStreamPlayer and most video players, but not web browsers as they don't support Theora.
- AVI container with MJPEG for video and uncompressed audio (.avi file extension). Lossy compression, medium file sizes, fast encoding. The lossy compression quality can be adjusted by changing ProjectSettings.editor/movie_writer/video_quality. The resulting file can be viewed in most video players, but it must be converted to another format for viewing on the web or by Godot with VideoStreamPlayer. MJPEG does not support transparency. AVI output is currently limited to a file of 4 GB in size at most.
- PNG image sequence for video and WAV for audio (.png file extension). Lossless compression, large file sizes, slow encoding. Designed to be encoded to a video file with another tool such as FFmpeg [https://ffmpeg.org/] after recording. Transparency is currently not supported, even if the root viewport is set to be transparent.

If you need to encode to a different format or pipe a stream through third-party software, you can extend the MovieWriter class to create your own movie writers. This should typically be done using GDExtension for performance reasons.

Editor usage: A default movie file path can be specified in ProjectSettings.editor/movie_writer/movie_file. Alternatively, for running single scenes, a movie_file metadata can be added to the root node, specifying the path to a movie file that will be used when recording that scene. Once a path is set, click the video reel icon in the top-right corner of the editor to enable Movie Maker mode, then run any scene as usual. The engine will start recording as soon as the splash screen is finished, and it will only stop recording when the engine quits. Click the video reel icon again to disable Movie Maker mode. Note that toggling Movie Maker mode does not affect project instances that are already running.

Note: MovieWriter is available for use in both the editor and exported projects, but it is not designed for use by end users to record videos while playing. Players wishing to record gameplay videos should install tools such as OBS Studio [https://obsproject.com/] or SimpleScreenRecorder [https://www.maartenbaert.be/simplescreenrecorder/] instead.

Note: MJPEG support (.avi file extension) depends on the jpg module being enabled at compile time (default behavior).

Note: OGV support (.ogv file extension) depends on the theora module being enabled at compile time (default behavior). Theora compression is only available in editor binaries.

## Methods

int | _get_audio_mix_rate() virtual required const
SpeakerMode | _get_audio_speaker_mode() virtual required const
PackedStringArray | _get_supported_extensions() virtual required const
bool | _handles_file(path: String) virtual required const
Error | _write_begin(movie_size: Vector2i, fps: int, base_path: String) virtual required
void | _write_end() virtual required
Error | _write_frame(frame_image: Image, audio_frame_block: const void*) virtual required
void | add_writer(writer: MovieWriter) static

---

## Method Descriptions

int _get_audio_mix_rate() virtual required const 

Called when the audio sample rate used for recording the audio is requested by the engine. The value returned must be specified in Hz. Defaults to 48000 Hz if _get_audio_mix_rate() is not overridden.

---

SpeakerMode _get_audio_speaker_mode() virtual required const 

Called when the audio speaker mode used for recording the audio is requested by the engine. This can affect the number of output channels in the resulting audio file/stream. Defaults to AudioServer.SPEAKER_MODE_STEREO if _get_audio_speaker_mode() is not overridden.

---

PackedStringArray _get_supported_extensions() virtual required const 

Returns the list of supported filename extensions for movies written with this MovieWriter.

---

bool _handles_file(path: String) virtual required const 

Called when the engine determines whether this MovieWriter is able to handle the file at path. Must return true if this MovieWriter is able to handle the given file path, false otherwise. Typically, _handles_file() is overridden as follows to allow the user to record a file at any path with a given file extension:

```gdscript
func _handles_file(path):
    # Allows specifying an output file with a `.mkv` file extension (case-insensitive),
    # either in the Project Settings or with the `--write-movie ` command line argument.
    return path.get_extension().to_lower() == "mkv"
```

---

Error _write_begin(movie_size: Vector2i, fps: int, base_path: String) virtual required 

Called once before the engine starts writing video and audio data. movie_size is the width and height of the video to save. fps is the number of frames per second specified in the project settings or using the --fixed-fps  command line argument.

---

void _write_end() virtual required 

Called when the engine finishes writing. This occurs when the engine quits by pressing the window manager's close button, or when SceneTree.quit() is called.

Note: Pressing Ctrl + C on the terminal running the editor/project does not result in _write_end() being called.

---

Error _write_frame(frame_image: Image, audio_frame_block: const void*) virtual required 

Called at the end of every rendered frame. The frame_image and audio_frame_block function arguments should be written to.

---

void add_writer(writer: MovieWriter) static 

Adds a writer to be usable by the engine. The supported file extensions can be set by overriding _handles_file().

Note: add_writer() must be called early enough in the engine initialization to work, as movie writing is designed to start at the same time as the rest of the engine.
# MultiplayerAPI

Inherits: RefCounted < Object

Inherited By: MultiplayerAPIExtension, SceneMultiplayer

High-level multiplayer API interface.

## Description

Base class for high-level multiplayer API implementations. See also MultiplayerPeer.

By default, SceneTree has a reference to an implementation of this class and uses it to provide multiplayer capabilities (i.e. RPCs) across the whole scene.

It is possible to override the MultiplayerAPI instance used by specific tree branches by calling the SceneTree.set_multiplayer() method, effectively allowing to run both client and server in the same scene.

It is also possible to extend or replace the default implementation via scripting or native extensions. See MultiplayerAPIExtension for details about extensions, SceneMultiplayer for the details about the default implementation.

## Properties

MultiplayerPeer | multiplayer_peer

## Methods

MultiplayerAPI | create_default_interface() static
StringName | get_default_interface() static
PackedInt32Array | get_peers()
int | get_remote_sender_id()
int | get_unique_id()
bool | has_multiplayer_peer()
bool | is_server()
Error | object_configuration_add(object: Object, configuration: Variant)
Error | object_configuration_remove(object: Object, configuration: Variant)
Error | poll()
Error | rpc(peer: int, object: Object, method: StringName, arguments: Array = [])
void | set_default_interface(interface_name: StringName) static

---

## Signals

connected_to_server() 

Emitted when this MultiplayerAPI's multiplayer_peer successfully connected to a server. Only emitted on clients.

---

connection_failed() 

Emitted when this MultiplayerAPI's multiplayer_peer fails to establish a connection to a server. Only emitted on clients.

---

peer_connected(id: int) 

Emitted when this MultiplayerAPI's multiplayer_peer connects with a new peer. ID is the peer ID of the new peer. Clients get notified when other clients connect to the same server. Upon connecting to a server, a client also receives this signal for the server (with ID being 1).

---

peer_disconnected(id: int) 

Emitted when this MultiplayerAPI's multiplayer_peer disconnects from a peer. Clients get notified when other clients disconnect from the same server.

---

server_disconnected() 

Emitted when this MultiplayerAPI's multiplayer_peer disconnects from server. Only emitted on clients.

---

## Enumerations

enum RPCMode
RPCMode RPC_MODE_DISABLED = 0

Used with Node.rpc_config() to disable a method or property for all RPC calls, making it unavailable. Default for all methods.

RPCMode RPC_MODE_ANY_PEER = 1

Used with Node.rpc_config() to set a method to be callable remotely by any peer. Analogous to the @rpc("any_peer") annotation. Calls are accepted from all remote peers, no matter if they are node's authority or not.

RPCMode RPC_MODE_AUTHORITY = 2

Used with Node.rpc_config() to set a method to be callable remotely only by the current multiplayer authority (which is the server by default). Analogous to the @rpc("authority") annotation. See Node.set_multiplayer_authority().

---

## Property Descriptions

MultiplayerPeer multiplayer_peer 

- void set_multiplayer_peer(value: MultiplayerPeer)
- MultiplayerPeer get_multiplayer_peer()

The peer object to handle the RPC system (effectively enabling networking when set). Depending on the peer itself, the MultiplayerAPI will become a network server (check with is_server()) and will set root node's network mode to authority, or it will become a regular client peer. All child nodes are set to inherit the network mode by default. Handling of networking-related events (connection, disconnection, new clients) is done by connecting to MultiplayerAPI's signals.

---

## Method Descriptions

MultiplayerAPI create_default_interface() static 

Returns a new instance of the default MultiplayerAPI.

---

StringName get_default_interface() static 

Returns the default MultiplayerAPI implementation class name. This is usually "SceneMultiplayer" when SceneMultiplayer is available. See set_default_interface().

---

PackedInt32Array get_peers() 

Returns the peer IDs of all connected peers of this MultiplayerAPI's multiplayer_peer.

---

int get_remote_sender_id() 

Returns the sender's peer ID for the RPC currently being executed.

Note: This method returns 0 when called outside of an RPC. As such, the original peer ID may be lost when code execution is delayed (such as with GDScript's await keyword).

---

int get_unique_id() 

Returns the unique peer ID of this MultiplayerAPI's multiplayer_peer.

---

bool has_multiplayer_peer() 

Returns true if there is a multiplayer_peer set.

---

bool is_server() 

Returns true if this MultiplayerAPI's multiplayer_peer is valid and in server mode (listening for connections).

---

Error object_configuration_add(object: Object, configuration: Variant) 

Notifies the MultiplayerAPI of a new configuration for the given object. This method is used internally by SceneTree to configure the root path for this MultiplayerAPI (passing null and a valid NodePath as configuration). This method can be further used by MultiplayerAPI implementations to provide additional features, refer to specific implementation (e.g. SceneMultiplayer) for details on how they use it.

Note: This method is mostly relevant when extending or overriding the MultiplayerAPI behavior via MultiplayerAPIExtension.

---

Error object_configuration_remove(object: Object, configuration: Variant) 

Notifies the MultiplayerAPI to remove a configuration for the given object. This method is used internally by SceneTree to configure the root path for this MultiplayerAPI (passing null and an empty NodePath as configuration). This method can be further used by MultiplayerAPI implementations to provide additional features, refer to specific implementation (e.g. SceneMultiplayer) for details on how they use it.

Note: This method is mostly relevant when extending or overriding the MultiplayerAPI behavior via MultiplayerAPIExtension.

---

Error poll() 

Method used for polling the MultiplayerAPI. You only need to worry about this if you set SceneTree.multiplayer_poll to false. By default, SceneTree will poll its MultiplayerAPI(s) for you.

Note: This method results in RPCs being called, so they will be executed in the same context of this function (e.g. _process, physics, Thread).

---

Error rpc(peer: int, object: Object, method: StringName, arguments: Array = []) 

Sends an RPC to the target peer. The given method will be called on the remote object with the provided arguments. The RPC may also be called locally depending on the implementation and RPC configuration. See Node.rpc() and Node.rpc_config().

Note: Prefer using Node.rpc(), Node.rpc_id(), or my_method.rpc(peer, arg1, arg2, ...) (in GDScript), since they are faster. This method is mostly useful in conjunction with MultiplayerAPIExtension when extending or replacing the multiplayer capabilities.

---

void set_default_interface(interface_name: StringName) static 

Sets the default MultiplayerAPI implementation class. This method can be used by modules and extensions to configure which implementation will be used by SceneTree when the engine starts.
# MultiplayerAPIExtension

Inherits: MultiplayerAPI < RefCounted < Object

Base class used for extending the MultiplayerAPI.

## Description

This class can be used to extend or replace the default MultiplayerAPI implementation via script or extensions.

The following example extend the default implementation (SceneMultiplayer) by logging every RPC being made, and every object being configured for replication.

```
extends MultiplayerAPIExtension
class_name LogMultiplayer
# We want to extend the default SceneMultiplayer.
var base_multiplayer = SceneMultiplayer.new()
func _init():
    # Just passthrough base signals (copied to var to avoid cyclic reference)
    var cts = connected_to_server
    var cf = connection_failed
    var sd = server_disconnected
    var pc = peer_connected
    var pd = peer_disconnected
    base_multiplayer.connected_to_server.connect(func(): cts.emit())
    base_multiplayer.connection_failed.connect(func(): cf.emit())
    base_multiplayer.server_disconnected.connect(func(): sd.emit())
    base_multiplayer.peer_connected.connect(func(id): pc.emit(id))
    base_multiplayer.peer_disconnected.connect(func(id): pd.emit(id))
func _poll():
    return base_multiplayer.poll()
# Log RPC being made and forward it to the default multiplayer.
func _rpc(peer: int, object: Object, method: StringName, args: Array) -> Error:
    print("Got RPC for %d: %s::%s(%s)" % [peer, object, method, args])
    return base_multiplayer.rpc(peer, object, method, args)
# Log configuration add. E.g. root path (nullptr, NodePath), replication (Node, Spawner|Synchronizer), custom.
func _object_configuration_add(object, config: Variant) -> Error:
    if config is MultiplayerSynchronizer:
        print("Adding synchronization configuration for %s. Synchronizer: %s" % [object, config])
    elif config is MultiplayerSpawner:
        print("Adding node %s to the spawn list. Spawner: %s" % [object, config])
    return base_multiplayer.object_configuration_add(object, config)
# Log configuration remove. E.g. root path (nullptr, NodePath), replication (Node, Spawner|Synchronizer), custom.
func _object_configuration_remove(object, config: Variant) -> Error:
    if config is MultiplayerSynchronizer:
        print("Removing synchronization configuration for %s. Synchronizer: %s" % [object, config])
    elif config is MultiplayerSpawner:
        print("Removing node %s from the spawn list. Spawner: %s" % [object, config])
    return base_multiplayer.object_configuration_remove(object, config)
# These can be optional, but in our case we want to extend SceneMultiplayer, so forward everything.
func _set_multiplayer_peer(p_peer: MultiplayerPeer):
    base_multiplayer.multiplayer_peer = p_peer
func _get_multiplayer_peer() -> MultiplayerPeer:
    return base_multiplayer.multiplayer_peer
func _get_unique_id() -> int:
    return base_multiplayer.get_unique_id()
func _get_remote_sender_id() -> int:
    return base_multiplayer.get_remote_sender_id()
func _get_peer_ids() -> PackedInt32Array:
    return base_multiplayer.get_peers()
```

Then in your main scene or in an autoload call SceneTree.set_multiplayer() to start using your custom MultiplayerAPI:

```
# autoload.gd
func _enter_tree():
    # Sets our custom multiplayer as the main one in SceneTree.
    get_tree().set_multiplayer(LogMultiplayer.new())
```

Native extensions can alternatively use the MultiplayerAPI.set_default_interface() method during initialization to configure themselves as the default implementation.

## Methods

MultiplayerPeer | _get_multiplayer_peer() virtual
PackedInt32Array | _get_peer_ids() virtual const
int | _get_remote_sender_id() virtual const
int | _get_unique_id() virtual const
Error | _object_configuration_add(object: Object, configuration: Variant) virtual
Error | _object_configuration_remove(object: Object, configuration: Variant) virtual
Error | _poll() virtual
Error | _rpc(peer: int, object: Object, method: StringName, args: Array) virtual
void | _set_multiplayer_peer(multiplayer_peer: MultiplayerPeer) virtual

---

## Method Descriptions

MultiplayerPeer _get_multiplayer_peer() virtual 

Called when the MultiplayerAPI.multiplayer_peer is retrieved.

---

PackedInt32Array _get_peer_ids() virtual const 

Callback for MultiplayerAPI.get_peers().

---

int _get_remote_sender_id() virtual const 

Callback for MultiplayerAPI.get_remote_sender_id().

---

int _get_unique_id() virtual const 

Callback for MultiplayerAPI.get_unique_id().

---

Error _object_configuration_add(object: Object, configuration: Variant) virtual 

Callback for MultiplayerAPI.object_configuration_add().

---

Error _object_configuration_remove(object: Object, configuration: Variant) virtual 

Callback for MultiplayerAPI.object_configuration_remove().

---

Error _poll() virtual 

Callback for MultiplayerAPI.poll().

---

Error _rpc(peer: int, object: Object, method: StringName, args: Array) virtual 

Callback for MultiplayerAPI.rpc().

---

void _set_multiplayer_peer(multiplayer_peer: MultiplayerPeer) virtual 

Called when the MultiplayerAPI.multiplayer_peer is set.
# MultiplayerPeer

Inherits: PacketPeer < RefCounted < Object

Inherited By: ENetMultiplayerPeer, MultiplayerPeerExtension, OfflineMultiplayerPeer, WebRTCMultiplayerPeer, WebSocketMultiplayerPeer

Abstract class for specialized PacketPeers used by the MultiplayerAPI.

## Description

Manages the connection with one or more remote peers acting as server or client and assigning unique IDs to each of them. See also MultiplayerAPI.

Note: The MultiplayerAPI protocol is an implementation detail and isn't meant to be used by non-Godot servers. It may change without notice.

Note: When exporting to Android, make sure to enable the INTERNET permission in the Android export preset before exporting the project or using one-click deploy. Otherwise, network communication of any kind will be blocked by Android.

## Tutorials

- High-level multiplayer

## Properties

bool | refuse_new_connections | false
int | transfer_channel | 0
TransferMode | transfer_mode | 2

## Methods

void | close()
void | disconnect_peer(peer: int, force: bool = false)
int | generate_unique_id() const
ConnectionStatus | get_connection_status() const
int | get_packet_channel() const
TransferMode | get_packet_mode() const
int | get_packet_peer() const
int | get_unique_id() const
bool | is_server_relay_supported() const
void | poll()
void | set_target_peer(id: int)

---

## Signals

peer_connected(id: int) 

Emitted when a remote peer connects.

---

peer_disconnected(id: int) 

Emitted when a remote peer has disconnected.

---

## Enumerations

enum ConnectionStatus
ConnectionStatus CONNECTION_DISCONNECTED = 0

The MultiplayerPeer is disconnected.

ConnectionStatus CONNECTION_CONNECTING = 1

The MultiplayerPeer is currently connecting to a server.

ConnectionStatus CONNECTION_CONNECTED = 2

This MultiplayerPeer is connected.

---

enum TransferMode
TransferMode TRANSFER_MODE_UNRELIABLE = 0

Packets are not acknowledged, no resend attempts are made for lost packets. Packets may arrive in any order. Potentially faster than TRANSFER_MODE_UNRELIABLE_ORDERED. Use for non-critical data, and always consider whether the order matters.

TransferMode TRANSFER_MODE_UNRELIABLE_ORDERED = 1

Packets are not acknowledged, no resend attempts are made for lost packets. Packets are received in the order they were sent in. Potentially faster than TRANSFER_MODE_RELIABLE. Use for non-critical data or data that would be outdated if received late due to resend attempt(s) anyway, for example movement and positional data.

TransferMode TRANSFER_MODE_RELIABLE = 2

Packets must be received and resend attempts should be made until the packets are acknowledged. Packets must be received in the order they were sent in. Most reliable transfer mode, but potentially the slowest due to the overhead. Use for critical data that must be transmitted and arrive in order, for example an ability being triggered or a chat message. Consider carefully if the information really is critical, and use sparingly.

---

## Constants

TARGET_PEER_BROADCAST = 0 

Packets are sent to all connected peers.

TARGET_PEER_SERVER = 1 

Packets are sent to the remote peer acting as server.

---

## Property Descriptions

bool refuse_new_connections = false 

- void set_refuse_new_connections(value: bool)
- bool is_refusing_new_connections()

If true, this MultiplayerPeer refuses new connections.

---

int transfer_channel = 0 

- void set_transfer_channel(value: int)
- int get_transfer_channel()

The channel to use to send packets. Many network APIs such as ENet and WebRTC allow the creation of multiple independent channels which behaves, in a way, like separate connections. This means that reliable data will only block delivery of other packets on that channel, and ordering will only be in respect to the channel the packet is being sent on. Using different channels to send different and independent state updates is a common way to optimize network usage and decrease latency in fast-paced games.

Note: The default channel (0) actually works as 3 separate channels (one for each TransferMode) so that TRANSFER_MODE_RELIABLE and TRANSFER_MODE_UNRELIABLE_ORDERED does not interact with each other by default. Refer to the specific network API documentation (e.g. ENet or WebRTC) to learn how to set up channels correctly.

---

TransferMode transfer_mode = 2 

- void set_transfer_mode(value: TransferMode)
- TransferMode get_transfer_mode()

The manner in which to send packets to the target peer. See the set_target_peer() method.

---

## Method Descriptions

void close() 

Immediately close the multiplayer peer returning to the state CONNECTION_DISCONNECTED. Connected peers will be dropped without emitting peer_disconnected.

---

void disconnect_peer(peer: int, force: bool = false) 

Disconnects the given peer from this host. If force is true the peer_disconnected signal will not be emitted for this peer.

---

int generate_unique_id() const 

Returns a randomly generated integer that can be used as a network unique ID.

---

ConnectionStatus get_connection_status() const 

Returns the current state of the connection.

---

int get_packet_channel() const 

Returns the channel over which the next available packet was received. See PacketPeer.get_available_packet_count().

---

TransferMode get_packet_mode() const 

Returns the transfer mode the remote peer used to send the next available packet. See PacketPeer.get_available_packet_count().

---

int get_packet_peer() const 

Returns the ID of the MultiplayerPeer who sent the next available packet. See PacketPeer.get_available_packet_count().

---

int get_unique_id() const 

Returns the ID of this MultiplayerPeer.

---

bool is_server_relay_supported() const 

Returns true if the server can act as a relay in the current configuration. That is, if the higher level MultiplayerAPI should notify connected clients of other peers, and implement a relay protocol to allow communication between them.

---

void poll() 

Waits up to 1 second to receive a new network event.

---

void set_target_peer(id: int) 

Sets the peer to which packets will be sent.

The id can be one of: TARGET_PEER_BROADCAST to send to all connected peers, TARGET_PEER_SERVER to send to the peer acting as server, a valid peer ID to send to that specific peer, a negative peer ID to send to all peers except that one. By default, the target peer is TARGET_PEER_BROADCAST.
# MultiplayerPeerExtension

Inherits: MultiplayerPeer < PacketPeer < RefCounted < Object

Class that can be inherited to implement custom multiplayer API networking layers via GDExtension.

## Description

This class is designed to be inherited from a GDExtension plugin to implement custom networking layers for the multiplayer API (such as WebRTC). All the methods below must be implemented to have a working custom multiplayer implementation. See also MultiplayerAPI.

## Methods

void | _close() virtual required
void | _disconnect_peer(peer: int, force: bool) virtual required
int | _get_available_packet_count() virtual required const
ConnectionStatus | _get_connection_status() virtual required const
int | _get_max_packet_size() virtual required const
Error | _get_packet(r_buffer: const uint8_t **, r_buffer_size: int32_t*) virtual
int | _get_packet_channel() virtual required const
TransferMode | _get_packet_mode() virtual required const
int | _get_packet_peer() virtual required const
PackedByteArray | _get_packet_script() virtual
int | _get_transfer_channel() virtual required const
TransferMode | _get_transfer_mode() virtual required const
int | _get_unique_id() virtual required const
bool | _is_refusing_new_connections() virtual const
bool | _is_server() virtual required const
bool | _is_server_relay_supported() virtual const
void | _poll() virtual required
Error | _put_packet(buffer: const uint8_t*, buffer_size: int) virtual
Error | _put_packet_script(buffer: PackedByteArray) virtual
void | _set_refuse_new_connections(enable: bool) virtual
void | _set_target_peer(peer: int) virtual required
void | _set_transfer_channel(channel: int) virtual required
void | _set_transfer_mode(mode: TransferMode) virtual required

---

## Method Descriptions

void _close() virtual required 

Called when the multiplayer peer should be immediately closed (see MultiplayerPeer.close()).

---

void _disconnect_peer(peer: int, force: bool) virtual required 

Called when the connected peer should be forcibly disconnected (see MultiplayerPeer.disconnect_peer()).

---

int _get_available_packet_count() virtual required const 

Called when the available packet count is internally requested by the MultiplayerAPI.

---

ConnectionStatus _get_connection_status() virtual required const 

Called when the connection status is requested on the MultiplayerPeer (see MultiplayerPeer.get_connection_status()).

---

int _get_max_packet_size() virtual required const 

Called when the maximum allowed packet size (in bytes) is requested by the MultiplayerAPI.

---

Error _get_packet(r_buffer: const uint8_t **, r_buffer_size: int32_t*) virtual 

Called when a packet needs to be received by the MultiplayerAPI, with r_buffer_size being the size of the binary r_buffer in bytes.

---

int _get_packet_channel() virtual required const 

Called to get the channel over which the next available packet was received. See MultiplayerPeer.get_packet_channel().

---

TransferMode _get_packet_mode() virtual required const 

Called to get the transfer mode the remote peer used to send the next available packet. See MultiplayerPeer.get_packet_mode().

---

int _get_packet_peer() virtual required const 

Called when the ID of the MultiplayerPeer who sent the most recent packet is requested (see MultiplayerPeer.get_packet_peer()).

---

PackedByteArray _get_packet_script() virtual 

Called when a packet needs to be received by the MultiplayerAPI, if _get_packet() isn't implemented. Use this when extending this class via GDScript.

---

int _get_transfer_channel() virtual required const 

Called when the transfer channel to use is read on this MultiplayerPeer (see MultiplayerPeer.transfer_channel).

---

TransferMode _get_transfer_mode() virtual required const 

Called when the transfer mode to use is read on this MultiplayerPeer (see MultiplayerPeer.transfer_mode).

---

int _get_unique_id() virtual required const 

Called when the unique ID of this MultiplayerPeer is requested (see MultiplayerPeer.get_unique_id()). The value must be between 1 and 2147483647.

---

bool _is_refusing_new_connections() virtual const 

Called when the "refuse new connections" status is requested on this MultiplayerPeer (see MultiplayerPeer.refuse_new_connections).

---

bool _is_server() virtual required const 

Called when the "is server" status is requested on the MultiplayerAPI. See MultiplayerAPI.is_server().

---

bool _is_server_relay_supported() virtual const 

Called to check if the server can act as a relay in the current configuration. See MultiplayerPeer.is_server_relay_supported().

---

void _poll() virtual required 

Called when the MultiplayerAPI is polled. See MultiplayerAPI.poll().

---

Error _put_packet(buffer: const uint8_t*, buffer_size: int) virtual 

Called when a packet needs to be sent by the MultiplayerAPI, with buffer_size being the size of the binary buffer in bytes.

---

Error _put_packet_script(buffer: PackedByteArray) virtual 

Called when a packet needs to be sent by the MultiplayerAPI, if _put_packet() isn't implemented. Use this when extending this class via GDScript.

---

void _set_refuse_new_connections(enable: bool) virtual 

Called when the "refuse new connections" status is set on this MultiplayerPeer (see MultiplayerPeer.refuse_new_connections).

---

void _set_target_peer(peer: int) virtual required 

Called when the target peer to use is set for this MultiplayerPeer (see MultiplayerPeer.set_target_peer()).

---

void _set_transfer_channel(channel: int) virtual required 

Called when the channel to use is set for this MultiplayerPeer (see MultiplayerPeer.transfer_channel).

---

void _set_transfer_mode(mode: TransferMode) virtual required 

Called when the transfer mode is set on this MultiplayerPeer (see MultiplayerPeer.transfer_mode).
# Mutex

Inherits: RefCounted < Object

A binary Semaphore for synchronization of multiple Threads.

## Description

A synchronization mutex (mutual exclusion). This is used to synchronize multiple Threads, and is equivalent to a binary Semaphore. It guarantees that only one thread can access a critical section at a time.

This is a reentrant mutex, meaning that it can be locked multiple times by one thread, provided it also unlocks it as many times.

Warning: To ensure proper cleanup without crashes or deadlocks, the following conditions must be met:

- When a Mutex's reference count reaches zero and it is therefore destroyed, no threads (including the one on which the destruction will happen) must have it locked.
- When a Thread's reference count reaches zero and it is therefore destroyed, it must not have any mutex locked.

## Tutorials

- Using multiple threads
- Thread-safe APIs

## Methods

void | lock()
bool | try_lock()
void | unlock()

---

## Method Descriptions

void lock() 

Locks this Mutex, blocks until it is unlocked by the current owner.

Note: This function returns without blocking if the thread already has ownership of the mutex.

---

bool try_lock() 

Tries locking this Mutex, but does not block. Returns true on success, false otherwise.

Note: This function returns true if the thread already has ownership of the mutex.

---

void unlock() 

Unlocks this Mutex, leaving it to other threads.

Note: If a thread called lock() or try_lock() multiple times while already having ownership of the mutex, it must also call unlock() the same number of times in order to unlock it correctly.

Warning: Calling unlock() more times than lock() on a given thread, thus ending up trying to unlock a non-locked mutex, is wrong and may causes crashes or deadlocks.
# NativeMenu

Inherits: Object

A server interface for OS native menus.

## Description

NativeMenu handles low-level access to the OS native global menu bar and popup menus.

Note: This is low-level API, consider using MenuBar with MenuBar.prefer_global_menu set to true, and PopupMenu with PopupMenu.prefer_native_menu set to true.

To create a menu, use create_menu(), add menu items using add_*_item methods. To remove a menu, use free_menu().

```gdscript
var menu
func _menu_callback(item_id):
    if item_id == "ITEM_CUT":
        cut()
    elif item_id == "ITEM_COPY":
        copy()
    elif item_id == "ITEM_PASTE":
        paste()
func _enter_tree():
    # Create new menu and add items:
    menu = NativeMenu.create_menu()
    NativeMenu.add_item(menu, "Cut", _menu_callback, Callable(), "ITEM_CUT")
    NativeMenu.add_item(menu, "Copy", _menu_callback, Callable(), "ITEM_COPY")
    NativeMenu.add_separator(menu)
    NativeMenu.add_item(menu, "Paste", _menu_callback, Callable(), "ITEM_PASTE")
func _on_button_pressed():
    # Show popup menu at mouse position:
    NativeMenu.popup(menu, DisplayServer.mouse_get_position())
func _exit_tree():
    # Remove menu when it's no longer needed:
    NativeMenu.free_menu(menu)
```

## Methods

int | add_check_item(rid: RID, label: String, callback: Callable = Callable(), key_callback: Callable = Callable(), tag: Variant = null, accelerator: Key = 0, index: int = -1)
int | add_icon_check_item(rid: RID, icon: Texture2D, label: String, callback: Callable = Callable(), key_callback: Callable = Callable(), tag: Variant = null, accelerator: Key = 0, index: int = -1)
int | add_icon_item(rid: RID, icon: Texture2D, label: String, callback: Callable = Callable(), key_callback: Callable = Callable(), tag: Variant = null, accelerator: Key = 0, index: int = -1)
int | add_icon_radio_check_item(rid: RID, icon: Texture2D, label: String, callback: Callable = Callable(), key_callback: Callable = Callable(), tag: Variant = null, accelerator: Key = 0, index: int = -1)
int | add_item(rid: RID, label: String, callback: Callable = Callable(), key_callback: Callable = Callable(), tag: Variant = null, accelerator: Key = 0, index: int = -1)
int | add_multistate_item(rid: RID, label: String, max_states: int, default_state: int, callback: Callable = Callable(), key_callback: Callable = Callable(), tag: Variant = null, accelerator: Key = 0, index: int = -1)
int | add_radio_check_item(rid: RID, label: String, callback: Callable = Callable(), key_callback: Callable = Callable(), tag: Variant = null, accelerator: Key = 0, index: int = -1)
int | add_separator(rid: RID, index: int = -1)
int | add_submenu_item(rid: RID, label: String, submenu_rid: RID, tag: Variant = null, index: int = -1)
void | clear(rid: RID)
RID | create_menu()
int | find_item_index_with_submenu(rid: RID, submenu_rid: RID) const
int | find_item_index_with_tag(rid: RID, tag: Variant) const
int | find_item_index_with_text(rid: RID, text: String) const
void | free_menu(rid: RID)
Key | get_item_accelerator(rid: RID, idx: int) const
Callable | get_item_callback(rid: RID, idx: int) const
int | get_item_count(rid: RID) const
Texture2D | get_item_icon(rid: RID, idx: int) const
int | get_item_indentation_level(rid: RID, idx: int) const
Callable | get_item_key_callback(rid: RID, idx: int) const
int | get_item_max_states(rid: RID, idx: int) const
int | get_item_state(rid: RID, idx: int) const
RID | get_item_submenu(rid: RID, idx: int) const
Variant | get_item_tag(rid: RID, idx: int) const
String | get_item_text(rid: RID, idx: int) const
String | get_item_tooltip(rid: RID, idx: int) const
float | get_minimum_width(rid: RID) const
Callable | get_popup_close_callback(rid: RID) const
Callable | get_popup_open_callback(rid: RID) const
Vector2 | get_size(rid: RID) const
RID | get_system_menu(menu_id: SystemMenus) const
String | get_system_menu_name(menu_id: SystemMenus) const
String | get_system_menu_text(menu_id: SystemMenus) const
bool | has_feature(feature: Feature) const
bool | has_menu(rid: RID) const
bool | has_system_menu(menu_id: SystemMenus) const
bool | is_item_checkable(rid: RID, idx: int) const
bool | is_item_checked(rid: RID, idx: int) const
bool | is_item_disabled(rid: RID, idx: int) const
bool | is_item_hidden(rid: RID, idx: int) const
bool | is_item_radio_checkable(rid: RID, idx: int) const
bool | is_opened(rid: RID) const
bool | is_system_menu(rid: RID) const
void | popup(rid: RID, position: Vector2i)
void | remove_item(rid: RID, idx: int)
void | set_interface_direction(rid: RID, is_rtl: bool)
void | set_item_accelerator(rid: RID, idx: int, keycode: Key)
void | set_item_callback(rid: RID, idx: int, callback: Callable)
void | set_item_checkable(rid: RID, idx: int, checkable: bool)
void | set_item_checked(rid: RID, idx: int, checked: bool)
void | set_item_disabled(rid: RID, idx: int, disabled: bool)
void | set_item_hidden(rid: RID, idx: int, hidden: bool)
void | set_item_hover_callbacks(rid: RID, idx: int, callback: Callable)
void | set_item_icon(rid: RID, idx: int, icon: Texture2D)
void | set_item_indentation_level(rid: RID, idx: int, level: int)
int | set_item_index(rid: RID, idx: int, target_idx: int)
void | set_item_key_callback(rid: RID, idx: int, key_callback: Callable)
void | set_item_max_states(rid: RID, idx: int, max_states: int)
void | set_item_radio_checkable(rid: RID, idx: int, checkable: bool)
void | set_item_state(rid: RID, idx: int, state: int)
void | set_item_submenu(rid: RID, idx: int, submenu_rid: RID)
void | set_item_tag(rid: RID, idx: int, tag: Variant)
void | set_item_text(rid: RID, idx: int, text: String)
void | set_item_tooltip(rid: RID, idx: int, tooltip: String)
void | set_minimum_width(rid: RID, width: float)
void | set_popup_close_callback(rid: RID, callback: Callable)
void | set_popup_open_callback(rid: RID, callback: Callable)
void | set_system_menu_text(menu_id: SystemMenus, name: String)

---

## Enumerations

enum Feature
Feature FEATURE_GLOBAL_MENU = 0

NativeMenu supports native global main menu.

Feature FEATURE_POPUP_MENU = 1

NativeMenu supports native popup menus.

Feature FEATURE_OPEN_CLOSE_CALLBACK = 2

NativeMenu supports menu open and close callbacks.

Feature FEATURE_HOVER_CALLBACK = 3

NativeMenu supports menu item hover callback.

Feature FEATURE_KEY_CALLBACK = 4

NativeMenu supports menu item accelerator/key callback.

---

enum SystemMenus
SystemMenus INVALID_MENU_ID = 0

Invalid special system menu ID.

SystemMenus MAIN_MENU_ID = 1

Global main menu ID.

SystemMenus APPLICATION_MENU_ID = 2

Application (first menu after "Apple" menu on macOS) menu ID.

SystemMenus WINDOW_MENU_ID = 3

"Window" menu ID (on macOS this menu includes standard window control items and a list of open windows).

SystemMenus HELP_MENU_ID = 4

"Help" menu ID (on macOS this menu includes help search bar).

SystemMenus DOCK_MENU_ID = 5

Dock icon right-click menu ID (on macOS this menu include standard application control items and a list of open windows).

---

## Method Descriptions

int add_check_item(rid: RID, label: String, callback: Callable = Callable(), key_callback: Callable = Callable(), tag: Variant = null, accelerator: Key = 0, index: int = -1) 

Adds a new checkable item with text label to the global menu rid.

Returns index of the inserted item, it's not guaranteed to be the same as index value.

An accelerator can optionally be defined, which is a keyboard shortcut that can be pressed to trigger the menu button even if it's not currently open. The accelerator is generally a combination of KeyModifierMasks and Keys using bitwise OR such as KEY_MASK_CTRL | KEY_A (Ctrl + A).

Note: The callback and key_callback Callables need to accept exactly one Variant parameter, the parameter passed to the Callables will be the value passed to tag.

Note: This method is implemented on macOS and Windows.

Note: On Windows, accelerator and key_callback are ignored.

---

int add_icon_check_item(rid: RID, icon: Texture2D, label: String, callback: Callable = Callable(), key_callback: Callable = Callable(), tag: Variant = null, accelerator: Key = 0, index: int = -1) 

Adds a new checkable item with text label and icon icon to the global menu rid.

Returns index of the inserted item, it's not guaranteed to be the same as index value.

An accelerator can optionally be defined, which is a keyboard shortcut that can be pressed to trigger the menu button even if it's not currently open. The accelerator is generally a combination of KeyModifierMasks and Keys using bitwise OR such as KEY_MASK_CTRL | KEY_A (Ctrl + A).

Note: The callback and key_callback Callables need to accept exactly one Variant parameter, the parameter passed to the Callables will be the value passed to tag.

Note: This method is implemented on macOS and Windows.

Note: On Windows, accelerator and key_callback are ignored.

---

int add_icon_item(rid: RID, icon: Texture2D, label: String, callback: Callable = Callable(), key_callback: Callable = Callable(), tag: Variant = null, accelerator: Key = 0, index: int = -1) 

Adds a new item with text label and icon icon to the global menu rid.

Returns index of the inserted item, it's not guaranteed to be the same as index value.

An accelerator can optionally be defined, which is a keyboard shortcut that can be pressed to trigger the menu button even if it's not currently open. The accelerator is generally a combination of KeyModifierMasks and Keys using bitwise OR such as KEY_MASK_CTRL | KEY_A (Ctrl + A).

Note: The callback and key_callback Callables need to accept exactly one Variant parameter, the parameter passed to the Callables will be the value passed to tag.

Note: This method is implemented on macOS and Windows.

Note: On Windows, accelerator and key_callback are ignored.

---

int add_icon_radio_check_item(rid: RID, icon: Texture2D, label: String, callback: Callable = Callable(), key_callback: Callable = Callable(), tag: Variant = null, accelerator: Key = 0, index: int = -1) 

Adds a new radio-checkable item with text label and icon icon to the global menu rid.

Returns index of the inserted item, it's not guaranteed to be the same as index value.

An accelerator can optionally be defined, which is a keyboard shortcut that can be pressed to trigger the menu button even if it's not currently open. The accelerator is generally a combination of KeyModifierMasks and Keys using bitwise OR such as KEY_MASK_CTRL | KEY_A (Ctrl + A).

Note: Radio-checkable items just display a checkmark, but don't have any built-in checking behavior and must be checked/unchecked manually. See set_item_checked() for more info on how to control it.

Note: The callback and key_callback Callables need to accept exactly one Variant parameter, the parameter passed to the Callables will be the value passed to tag.

Note: This method is implemented on macOS and Windows.

Note: On Windows, accelerator and key_callback are ignored.

---

int add_item(rid: RID, label: String, callback: Callable = Callable(), key_callback: Callable = Callable(), tag: Variant = null, accelerator: Key = 0, index: int = -1) 

Adds a new item with text label to the global menu rid.

Returns index of the inserted item, it's not guaranteed to be the same as index value.

An accelerator can optionally be defined, which is a keyboard shortcut that can be pressed to trigger the menu button even if it's not currently open. The accelerator is generally a combination of KeyModifierMasks and Keys using bitwise OR such as KEY_MASK_CTRL | KEY_A (Ctrl + A).

Note: The callback and key_callback Callables need to accept exactly one Variant parameter, the parameter passed to the Callables will be the value passed to tag.

Note: This method is implemented on macOS and Windows.

Note: On Windows, accelerator and key_callback are ignored.

---

int add_multistate_item(rid: RID, label: String, max_states: int, default_state: int, callback: Callable = Callable(), key_callback: Callable = Callable(), tag: Variant = null, accelerator: Key = 0, index: int = -1) 

Adds a new item with text label to the global menu rid.

Contrarily to normal binary items, multistate items can have more than two states, as defined by max_states. Each press or activate of the item will increase the state by one. The default value is defined by default_state.

Returns index of the inserted item, it's not guaranteed to be the same as index value.

An accelerator can optionally be defined, which is a keyboard shortcut that can be pressed to trigger the menu button even if it's not currently open. The accelerator is generally a combination of KeyModifierMasks and Keys using bitwise OR such as KEY_MASK_CTRL | KEY_A (Ctrl + A).

Note: By default, there's no indication of the current item state, it should be changed manually.

Note: The callback and key_callback Callables need to accept exactly one Variant parameter, the parameter passed to the Callables will be the value passed to tag.

Note: This method is implemented on macOS and Windows.

Note: On Windows, accelerator and key_callback are ignored.

---

int add_radio_check_item(rid: RID, label: String, callback: Callable = Callable(), key_callback: Callable = Callable(), tag: Variant = null, accelerator: Key = 0, index: int = -1) 

Adds a new radio-checkable item with text label to the global menu rid.

Returns index of the inserted item, it's not guaranteed to be the same as index value.

An accelerator can optionally be defined, which is a keyboard shortcut that can be pressed to trigger the menu button even if it's not currently open. The accelerator is generally a combination of KeyModifierMasks and Keys using bitwise OR such as KEY_MASK_CTRL | KEY_A (Ctrl + A).

Note: Radio-checkable items just display a checkmark, but don't have any built-in checking behavior and must be checked/unchecked manually. See set_item_checked() for more info on how to control it.

Note: The callback and key_callback Callables need to accept exactly one Variant parameter, the parameter passed to the Callables will be the value passed to tag.

Note: This method is implemented on macOS and Windows.

Note: On Windows, accelerator and key_callback are ignored.

---

int add_separator(rid: RID, index: int = -1) 

Adds a separator between items to the global menu rid. Separators also occupy an index.

Returns index of the inserted item, it's not guaranteed to be the same as index value.

Note: This method is implemented on macOS and Windows.

---

int add_submenu_item(rid: RID, label: String, submenu_rid: RID, tag: Variant = null, index: int = -1) 

Adds an item that will act as a submenu of the global menu rid. The submenu_rid argument is the RID of the global menu that will be shown when the item is clicked.

Returns index of the inserted item, it's not guaranteed to be the same as index value.

Note: This method is implemented on macOS and Windows.

---

void clear(rid: RID) 

Removes all items from the global menu rid.

Note: This method is implemented on macOS and Windows.

---

RID create_menu() 

Creates a new global menu object.

Note: This method is implemented on macOS and Windows.

---

int find_item_index_with_submenu(rid: RID, submenu_rid: RID) const 

Returns the index of the item with the submenu specified by submenu_rid. Indices are automatically assigned to each item by the engine.

Note: This method is implemented on macOS and Windows.

---

int find_item_index_with_tag(rid: RID, tag: Variant) const 

Returns the index of the item with the specified tag. Indices are automatically assigned to each item by the engine.

Note: This method is implemented on macOS and Windows.

---

int find_item_index_with_text(rid: RID, text: String) const 

Returns the index of the item with the specified text. Indices are automatically assigned to each item by the engine.

Note: This method is implemented on macOS and Windows.

---

void free_menu(rid: RID) 

Frees a global menu object created by this NativeMenu.

Note: This method is implemented on macOS and Windows.

---

Key get_item_accelerator(rid: RID, idx: int) const 

Returns the accelerator of the item at index idx. Accelerators are special combinations of keys that activate the item, no matter which control is focused.

Note: This method is implemented only on macOS.

---

Callable get_item_callback(rid: RID, idx: int) const 

Returns the callback of the item at index idx.

Note: This method is implemented on macOS and Windows.

---

int get_item_count(rid: RID) const 

Returns number of items in the global menu rid.

Note: This method is implemented on macOS and Windows.

---

Texture2D get_item_icon(rid: RID, idx: int) const 

Returns the icon of the item at index idx.

Note: This method is implemented on macOS and Windows.

---

int get_item_indentation_level(rid: RID, idx: int) const 

Returns the horizontal offset of the item at the given idx.

Note: This method is implemented only on macOS.

---

Callable get_item_key_callback(rid: RID, idx: int) const 

Returns the callback of the item accelerator at index idx.

Note: This method is implemented only on macOS.

---

int get_item_max_states(rid: RID, idx: int) const 

Returns number of states of a multistate item. See add_multistate_item() for details.

Note: This method is implemented on macOS and Windows.

---

int get_item_state(rid: RID, idx: int) const 

Returns the state of a multistate item. See add_multistate_item() for details.

Note: This method is implemented on macOS and Windows.

---

RID get_item_submenu(rid: RID, idx: int) const 

Returns the submenu ID of the item at index idx. See add_submenu_item() for more info on how to add a submenu.

Note: This method is implemented on macOS and Windows.

---

Variant get_item_tag(rid: RID, idx: int) const 

Returns the metadata of the specified item, which might be of any type. You can set it with set_item_tag(), which provides a simple way of assigning context data to items.

Note: This method is implemented on macOS and Windows.

---

String get_item_text(rid: RID, idx: int) const 

Returns the text of the item at index idx.

Note: This method is implemented on macOS and Windows.

---

String get_item_tooltip(rid: RID, idx: int) const 

Returns the tooltip associated with the specified index idx.

Note: This method is implemented only on macOS.

---

float get_minimum_width(rid: RID) const 

Returns global menu minimum width.

Note: This method is implemented only on macOS.

---

Callable get_popup_close_callback(rid: RID) const 

Returns global menu close callback.

Note: This method is implemented on macOS and Windows.

---

Callable get_popup_open_callback(rid: RID) const 

Returns global menu open callback.

Note: This method is implemented only on macOS.

---

Vector2 get_size(rid: RID) const 

Returns global menu size.

Note: This method is implemented on macOS and Windows.

---

RID get_system_menu(menu_id: SystemMenus) const 

Returns RID of a special system menu.

Note: This method is implemented only on macOS.

---

String get_system_menu_name(menu_id: SystemMenus) const 

Returns readable name of a special system menu.

Note: This method is implemented only on macOS.

---

String get_system_menu_text(menu_id: SystemMenus) const 

Returns the text of the system menu item.

Note: This method is implemented on macOS.

---

bool has_feature(feature: Feature) const 

Returns true if the specified feature is supported by the current NativeMenu, false otherwise.

Note: This method is implemented on macOS and Windows.

---

bool has_menu(rid: RID) const 

Returns true if rid is valid global menu.

Note: This method is implemented on macOS and Windows.

---

bool has_system_menu(menu_id: SystemMenus) const 

Returns true if a special system menu is supported.

Note: This method is implemented only on macOS.

---

bool is_item_checkable(rid: RID, idx: int) const 

Returns true if the item at index idx is checkable in some way, i.e. if it has a checkbox or radio button.

Note: This method is implemented on macOS and Windows.

---

bool is_item_checked(rid: RID, idx: int) const 

Returns true if the item at index idx is checked.

Note: This method is implemented on macOS and Windows.

---

bool is_item_disabled(rid: RID, idx: int) const 

Returns true if the item at index idx is disabled. When it is disabled it can't be selected, or its action invoked.

See set_item_disabled() for more info on how to disable an item.

Note: This method is implemented on macOS and Windows.

---

bool is_item_hidden(rid: RID, idx: int) const 

Returns true if the item at index idx is hidden.

See set_item_hidden() for more info on how to hide an item.

Note: This method is implemented only on macOS.

---

bool is_item_radio_checkable(rid: RID, idx: int) const 

Returns true if the item at index idx has radio button-style checkability.

Note: This is purely cosmetic; you must add the logic for checking/unchecking items in radio groups.

Note: This method is implemented on macOS and Windows.

---

bool is_opened(rid: RID) const 

Returns true if the menu is currently opened.

Note: This method is implemented only on macOS.

---

bool is_system_menu(rid: RID) const 

Return true is global menu is a special system menu.

Note: This method is implemented only on macOS.

---

void popup(rid: RID, position: Vector2i) 

Shows the global menu at position in the screen coordinates.

Note: This method is implemented on macOS and Windows.

---

void remove_item(rid: RID, idx: int) 

Removes the item at index idx from the global menu rid.

Note: The indices of items after the removed item will be shifted by one.

Note: This method is implemented on macOS and Windows.

---

void set_interface_direction(rid: RID, is_rtl: bool) 

Sets the menu text layout direction from right-to-left if is_rtl is true.

Note: This method is implemented on macOS and Windows.

---

void set_item_accelerator(rid: RID, idx: int, keycode: Key) 

Sets the accelerator of the item at index idx. keycode can be a single Key, or a combination of KeyModifierMasks and Keys using bitwise OR such as KEY_MASK_CTRL | KEY_A (Ctrl + A).

Note: This method is implemented only on macOS.

---

void set_item_callback(rid: RID, idx: int, callback: Callable) 

Sets the callback of the item at index idx. Callback is emitted when an item is pressed.

Note: The callback Callable needs to accept exactly one Variant parameter, the parameter passed to the Callable will be the value passed to the tag parameter when the menu item was created.

Note: This method is implemented on macOS and Windows.

---

void set_item_checkable(rid: RID, idx: int, checkable: bool) 

Sets whether the item at index idx has a checkbox. If false, sets the type of the item to plain text.

Note: This method is implemented on macOS and Windows.

---

void set_item_checked(rid: RID, idx: int, checked: bool) 

Sets the checkstate status of the item at index idx.

Note: This method is implemented on macOS and Windows.

---

void set_item_disabled(rid: RID, idx: int, disabled: bool) 

Enables/disables the item at index idx. When it is disabled, it can't be selected and its action can't be invoked.

Note: This method is implemented on macOS and Windows.

---

void set_item_hidden(rid: RID, idx: int, hidden: bool) 

Hides/shows the item at index idx. When it is hidden, an item does not appear in a menu and its action cannot be invoked.

Note: This method is implemented only on macOS.

---

void set_item_hover_callbacks(rid: RID, idx: int, callback: Callable) 

Sets the callback of the item at index idx. The callback is emitted when an item is hovered.

Note: The callback Callable needs to accept exactly one Variant parameter, the parameter passed to the Callable will be the value passed to the tag parameter when the menu item was created.

Note: This method is implemented only on macOS.

---

void set_item_icon(rid: RID, idx: int, icon: Texture2D) 

Replaces the Texture2D icon of the specified idx.

Note: This method is implemented on macOS and Windows.

Note: This method is not supported by macOS Dock menu items.

---

void set_item_indentation_level(rid: RID, idx: int, level: int) 

Sets the horizontal offset of the item at the given idx.

Note: This method is implemented only on macOS.

---

int set_item_index(rid: RID, idx: int, target_idx: int) 

Changes the index of the item at index idx to be at index target_idx. This can be used to move an item above other items.

Returns the new index of the moved item, it's not guaranteed to be the same as target_idx.

Note: The indices of any items between index idx and index target_idx will be shifted by one.

Note: This method is implemented on macOS and Windows.

---

void set_item_key_callback(rid: RID, idx: int, key_callback: Callable) 

Sets the callback of the item at index idx. Callback is emitted when its accelerator is activated.

Note: The key_callback Callable needs to accept exactly one Variant parameter, the parameter passed to the Callable will be the value passed to the tag parameter when the menu item was created.

Note: This method is implemented only on macOS.

---

void set_item_max_states(rid: RID, idx: int, max_states: int) 

Sets number of state of a multistate item. See add_multistate_item() for details.

Note: This method is implemented on macOS and Windows.

---

void set_item_radio_checkable(rid: RID, idx: int, checkable: bool) 

Sets the type of the item at the specified index idx to radio button. If false, sets the type of the item to plain text.

Note: This is purely cosmetic; you must add the logic for checking/unchecking items in radio groups.

Note: This method is implemented on macOS and Windows.

---

void set_item_state(rid: RID, idx: int, state: int) 

Sets the state of a multistate item. See add_multistate_item() for details.

Note: This method is implemented on macOS and Windows.

---

void set_item_submenu(rid: RID, idx: int, submenu_rid: RID) 

Sets the submenu RID of the item at index idx. The submenu is a global menu that would be shown when the item is clicked.

Note: This method is implemented on macOS and Windows.

---

void set_item_tag(rid: RID, idx: int, tag: Variant) 

Sets the metadata of an item, which may be of any type. You can later get it with get_item_tag(), which provides a simple way of assigning context data to items.

Note: This method is implemented on macOS and Windows.

---

void set_item_text(rid: RID, idx: int, text: String) 

Sets the text of the item at index idx.

Note: This method is implemented on macOS and Windows.

---

void set_item_tooltip(rid: RID, idx: int, tooltip: String) 

Sets the String tooltip of the item at the specified index idx.

Note: This method is implemented only on macOS.

---

void set_minimum_width(rid: RID, width: float) 

Sets the minimum width of the global menu.

Note: This method is implemented only on macOS.

---

void set_popup_close_callback(rid: RID, callback: Callable) 

Registers callable to emit when the menu is about to show.

Note: The OS can simulate menu opening to track menu item changes and global shortcuts, in which case the corresponding close callback is not triggered. Use is_opened() to check if the menu is currently opened.

Note: This method is implemented on macOS and Windows.

---

void set_popup_open_callback(rid: RID, callback: Callable) 

Registers callable to emit after the menu is closed.

Note: This method is implemented only on macOS.

---

void set_system_menu_text(menu_id: SystemMenus, name: String) 

Sets the text of the system menu item.

Note: This method is implemented on macOS.
# NavigationMeshGenerator

Deprecated: This class may be changed or removed in future versions.

Inherits: Object

Helper class for creating and clearing navigation meshes.

## Description

This class is responsible for creating and clearing 3D navigation meshes used as NavigationMesh resources inside NavigationRegion3D. The NavigationMeshGenerator has very limited to no use for 2D as the navigation mesh baking process expects 3D node types and 3D source geometry to parse.

The entire navigation mesh baking is best done in a separate thread as the voxelization, collision tests and mesh optimization steps involved are very slow and performance-intensive operations.

Navigation mesh baking happens in multiple steps and the result depends on 3D source geometry and properties of the NavigationMesh resource. In the first step, starting from a root node and depending on NavigationMesh properties all valid 3D source geometry nodes are collected from the SceneTree. Second, all collected nodes are parsed for their relevant 3D geometry data and a combined 3D mesh is build. Due to the many different types of parsable objects, from normal MeshInstance3Ds to CSGShape3Ds or various CollisionObject3Ds, some operations to collect geometry data can trigger RenderingServer and PhysicsServer3D synchronizations. Server synchronization can have a negative effect on baking time or framerate as it often involves Mutex locking for thread security. Many parsable objects and the continuous synchronization with other threaded Servers can increase the baking time significantly. On the other hand only a few but very large and complex objects will take some time to prepare for the Servers which can noticeably stall the next frame render. As a general rule the total number of parsable objects and their individual size and complexity should be balanced to avoid framerate issues or very long baking times. The combined mesh is then passed to the Recast Navigation Object to test the source geometry for walkable terrain suitable to NavigationMesh agent properties by creating a voxel world around the meshes bounding area.

The finalized navigation mesh is then returned and stored inside the NavigationMesh for use as a resource inside NavigationRegion3D nodes.

Note: Using meshes to not only define walkable surfaces but also obstruct navigation baking does not always work. The navigation baking has no concept of what is a geometry "inside" when dealing with mesh source geometry and this is intentional. Depending on current baking parameters, as soon as the obstructing mesh is large enough to fit a navigation mesh area inside, the baking will generate navigation mesh areas that are inside the obstructing source geometry mesh.

## Tutorials

- Using NavigationMeshes

## Methods

void | bake(navigation_mesh: NavigationMesh, root_node: Node)
void | bake_from_source_geometry_data(navigation_mesh: NavigationMesh, source_geometry_data: NavigationMeshSourceGeometryData3D, callback: Callable = Callable())
void | clear(navigation_mesh: NavigationMesh)
void | parse_source_geometry_data(navigation_mesh: NavigationMesh, source_geometry_data: NavigationMeshSourceGeometryData3D, root_node: Node, callback: Callable = Callable())

---

## Method Descriptions

void bake(navigation_mesh: NavigationMesh, root_node: Node) 

Deprecated: This method is deprecated due to core threading changes. To upgrade existing code, first create a NavigationMeshSourceGeometryData3D resource. Use this resource with parse_source_geometry_data() to parse the SceneTree for nodes that should contribute to the navigation mesh baking. The SceneTree parsing needs to happen on the main thread. After the parsing is finished use the resource with bake_from_source_geometry_data() to bake a navigation mesh.

Bakes the navigation_mesh with source geometry collected starting from the root_node.

---

void bake_from_source_geometry_data(navigation_mesh: NavigationMesh, source_geometry_data: NavigationMeshSourceGeometryData3D, callback: Callable = Callable()) 

Bakes the provided navigation_mesh with the data from the provided source_geometry_data. After the process is finished the optional callback will be called.

---

void clear(navigation_mesh: NavigationMesh) 

Removes all polygons and vertices from the provided navigation_mesh resource.

---

void parse_source_geometry_data(navigation_mesh: NavigationMesh, source_geometry_data: NavigationMeshSourceGeometryData3D, root_node: Node, callback: Callable = Callable()) 

Parses the SceneTree for source geometry according to the properties of navigation_mesh. Updates the provided source_geometry_data resource with the resulting data. The resource can then be used to bake a navigation mesh with bake_from_source_geometry_data(). After the process is finished the optional callback will be called.

Note: This function needs to run on the main thread or with a deferred call as the SceneTree is not thread-safe.

Performance: While convenient, reading data arrays from Mesh resources can affect the frame rate negatively. The data needs to be received from the GPU, stalling the RenderingServer in the process. For performance prefer the use of e.g. collision shapes or creating the data arrays entirely in code.
# NavigationPathQueryParameters2D

Experimental: This class may be changed or removed in future versions.

Inherits: RefCounted < Object

Provides parameters for 2D navigation path queries.

## Description

By changing various properties of this object, such as the start and target position, you can configure path queries to the NavigationServer2D.

## Tutorials

- Using NavigationPathQueryObjects

## Properties

Array[RID] | excluded_regions | []
Array[RID] | included_regions | []
RID | map | RID()
BitField[PathMetadataFlags] | metadata_flags | 7
int | navigation_layers | 1
PathPostProcessing | path_postprocessing | 0
float | path_return_max_length | 0.0
float | path_return_max_radius | 0.0
float | path_search_max_distance | 0.0
int | path_search_max_polygons | 4096
PathfindingAlgorithm | pathfinding_algorithm | 0
float | simplify_epsilon | 0.0
bool | simplify_path | false
Vector2 | start_position | Vector2(0, 0)
Vector2 | target_position | Vector2(0, 0)

---

## Enumerations

enum PathfindingAlgorithm
PathfindingAlgorithm PATHFINDING_ALGORITHM_ASTAR = 0

The path query uses the default A* pathfinding algorithm.

---

enum PathPostProcessing
PathPostProcessing PATH_POSTPROCESSING_CORRIDORFUNNEL = 0

Applies a funnel algorithm to the raw path corridor found by the pathfinding algorithm. This will result in the shortest path possible inside the path corridor. This postprocessing very much depends on the navigation mesh polygon layout and the created corridor. Especially tile- or gridbased layouts can face artificial corners with diagonal movement due to a jagged path corridor imposed by the cell shapes.

PathPostProcessing PATH_POSTPROCESSING_EDGECENTERED = 1

Centers every path position in the middle of the traveled navigation mesh polygon edge. This creates better paths for tile- or gridbased layouts that restrict the movement to the cells center.

PathPostProcessing PATH_POSTPROCESSING_NONE = 2

Applies no postprocessing and returns the raw path corridor as found by the pathfinding algorithm.

---

flags PathMetadataFlags: 

PathMetadataFlags PATH_METADATA_INCLUDE_NONE = 0

Don't include any additional metadata about the returned path.

PathMetadataFlags PATH_METADATA_INCLUDE_TYPES = 1

Include the type of navigation primitive (region or link) that each point of the path goes through.

PathMetadataFlags PATH_METADATA_INCLUDE_RIDS = 2

Include the RIDs of the regions and links that each point of the path goes through.

PathMetadataFlags PATH_METADATA_INCLUDE_OWNERS = 4

Include the ObjectIDs of the Objects which manage the regions and links each point of the path goes through.

PathMetadataFlags PATH_METADATA_INCLUDE_ALL = 7

Include all available metadata about the returned path.

---

## Property Descriptions

Array[RID] excluded_regions = [] 

- void set_excluded_regions(value: Array[RID])
- Array[RID] get_excluded_regions()

The list of region RIDs that will be excluded from the path query. Use NavigationRegion2D.get_rid() to get the RID associated with a NavigationRegion2D node.

Note: The returned array is copied and any changes to it will not update the original property value. To update the value you need to modify the returned array, and then set it to the property again.

---

Array[RID] included_regions = [] 

- void set_included_regions(value: Array[RID])
- Array[RID] get_included_regions()

The list of region RIDs that will be included by the path query. Use NavigationRegion2D.get_rid() to get the RID associated with a NavigationRegion2D node. If left empty all regions are included. If a region ends up being both included and excluded at the same time it will be excluded.

Note: The returned array is copied and any changes to it will not update the original property value. To update the value you need to modify the returned array, and then set it to the property again.

---

RID map = RID() 

- void set_map(value: RID)
- RID get_map()

The navigation map RID used in the path query.

---

BitField[PathMetadataFlags] metadata_flags = 7 

- void set_metadata_flags(value: BitField[PathMetadataFlags])
- BitField[PathMetadataFlags] get_metadata_flags()

Additional information to include with the navigation path.

---

int navigation_layers = 1 

- void set_navigation_layers(value: int)
- int get_navigation_layers()

The navigation layers the query will use (as a bitmask).

---

PathPostProcessing path_postprocessing = 0 

- void set_path_postprocessing(value: PathPostProcessing)
- PathPostProcessing get_path_postprocessing()

The path postprocessing applied to the raw path corridor found by the pathfinding_algorithm.

---

float path_return_max_length = 0.0 

- void set_path_return_max_length(value: float)
- float get_path_return_max_length()

The maximum allowed length of the returned path in world units. A path will be clipped when going over this length. A value of 0 or below counts as disabled.

---

float path_return_max_radius = 0.0 

- void set_path_return_max_radius(value: float)
- float get_path_return_max_radius()

The maximum allowed radius in world units that the returned path can be from the path start. The path will be clipped when going over this radius. A value of 0 or below counts as disabled.

Note: This will perform a circle shaped clip operation on the path with the first path position being the circle's center position.

---

float path_search_max_distance = 0.0 

- void set_path_search_max_distance(value: float)
- float get_path_search_max_distance()

The maximum distance a searched polygon can be away from the start polygon before the pathfinding cancels the search for a path to the (possibly unreachable or very far away) target position polygon. In this case the pathfinding resets and builds a path from the start polygon to the polygon that was found closest to the target position so far. A value of 0 or below counts as unlimited. In case of unlimited the pathfinding will search all polygons connected with the start polygon until either the target position polygon is found or all available polygon search options are exhausted.

---

int path_search_max_polygons = 4096 

- void set_path_search_max_polygons(value: int)
- int get_path_search_max_polygons()

The maximum number of polygons that are searched before the pathfinding cancels the search for a path to the (possibly unreachable or very far away) target position polygon. In this case the pathfinding resets and builds a path from the start polygon to the polygon that was found closest to the target position so far. A value of 0 or below counts as unlimited. In case of unlimited the pathfinding will search all polygons connected with the start polygon until either the target position polygon is found or all available polygon search options are exhausted.

---

PathfindingAlgorithm pathfinding_algorithm = 0 

- void set_pathfinding_algorithm(value: PathfindingAlgorithm)
- PathfindingAlgorithm get_pathfinding_algorithm()

The pathfinding algorithm used in the path query.

---

float simplify_epsilon = 0.0 

- void set_simplify_epsilon(value: float)
- float get_simplify_epsilon()

The path simplification amount in worlds units.

---

bool simplify_path = false 

- void set_simplify_path(value: bool)
- bool get_simplify_path()

If true a simplified version of the path will be returned with less critical path points removed. The simplification amount is controlled by simplify_epsilon. The simplification uses a variant of Ramer-Douglas-Peucker algorithm for curve point decimation.

Path simplification can be helpful to mitigate various path following issues that can arise with certain agent types and script behaviors. E.g. "steering" agents or avoidance in "open fields".

---

Vector2 start_position = Vector2(0, 0) 

- void set_start_position(value: Vector2)
- Vector2 get_start_position()

The pathfinding start position in global coordinates.

---

Vector2 target_position = Vector2(0, 0) 

- void set_target_position(value: Vector2)
- Vector2 get_target_position()

The pathfinding target position in global coordinates.
# NavigationPathQueryParameters3D

Experimental: This class may be changed or removed in future versions.

Inherits: RefCounted < Object

Provides parameters for 3D navigation path queries.

## Description

By changing various properties of this object, such as the start and target position, you can configure path queries to the NavigationServer3D.

## Tutorials

- Using NavigationPathQueryObjects

## Properties

Array[RID] | excluded_regions | []
Array[RID] | included_regions | []
RID | map | RID()
BitField[PathMetadataFlags] | metadata_flags | 7
int | navigation_layers | 1
PathPostProcessing | path_postprocessing | 0
float | path_return_max_length | 0.0
float | path_return_max_radius | 0.0
float | path_search_max_distance | 0.0
int | path_search_max_polygons | 4096
PathfindingAlgorithm | pathfinding_algorithm | 0
float | simplify_epsilon | 0.0
bool | simplify_path | false
Vector3 | start_position | Vector3(0, 0, 0)
Vector3 | target_position | Vector3(0, 0, 0)

---

## Enumerations

enum PathfindingAlgorithm
PathfindingAlgorithm PATHFINDING_ALGORITHM_ASTAR = 0

The path query uses the default A* pathfinding algorithm.

---

enum PathPostProcessing
PathPostProcessing PATH_POSTPROCESSING_CORRIDORFUNNEL = 0

Applies a funnel algorithm to the raw path corridor found by the pathfinding algorithm. This will result in the shortest path possible inside the path corridor. This postprocessing very much depends on the navigation mesh polygon layout and the created corridor. Especially tile- or gridbased layouts can face artificial corners with diagonal movement due to a jagged path corridor imposed by the cell shapes.

PathPostProcessing PATH_POSTPROCESSING_EDGECENTERED = 1

Centers every path position in the middle of the traveled navigation mesh polygon edge. This creates better paths for tile- or gridbased layouts that restrict the movement to the cells center.

PathPostProcessing PATH_POSTPROCESSING_NONE = 2

Applies no postprocessing and returns the raw path corridor as found by the pathfinding algorithm.

---

flags PathMetadataFlags: 

PathMetadataFlags PATH_METADATA_INCLUDE_NONE = 0

Don't include any additional metadata about the returned path.

PathMetadataFlags PATH_METADATA_INCLUDE_TYPES = 1

Include the type of navigation primitive (region or link) that each point of the path goes through.

PathMetadataFlags PATH_METADATA_INCLUDE_RIDS = 2

Include the RIDs of the regions and links that each point of the path goes through.

PathMetadataFlags PATH_METADATA_INCLUDE_OWNERS = 4

Include the ObjectIDs of the Objects which manage the regions and links each point of the path goes through.

PathMetadataFlags PATH_METADATA_INCLUDE_ALL = 7

Include all available metadata about the returned path.

---

## Property Descriptions

Array[RID] excluded_regions = [] 

- void set_excluded_regions(value: Array[RID])
- Array[RID] get_excluded_regions()

The list of region RIDs that will be excluded from the path query. Use NavigationRegion3D.get_rid() to get the RID associated with a NavigationRegion3D node.

Note: The returned array is copied and any changes to it will not update the original property value. To update the value you need to modify the returned array, and then set it to the property again.

---

Array[RID] included_regions = [] 

- void set_included_regions(value: Array[RID])
- Array[RID] get_included_regions()

The list of region RIDs that will be included by the path query. Use NavigationRegion3D.get_rid() to get the RID associated with a NavigationRegion3D node. If left empty all regions are included. If a region ends up being both included and excluded at the same time it will be excluded.

Note: The returned array is copied and any changes to it will not update the original property value. To update the value you need to modify the returned array, and then set it to the property again.

---

RID map = RID() 

- void set_map(value: RID)
- RID get_map()

The navigation map RID used in the path query.

---

BitField[PathMetadataFlags] metadata_flags = 7 

- void set_metadata_flags(value: BitField[PathMetadataFlags])
- BitField[PathMetadataFlags] get_metadata_flags()

Additional information to include with the navigation path.

---

int navigation_layers = 1 

- void set_navigation_layers(value: int)
- int get_navigation_layers()

The navigation layers the query will use (as a bitmask).

---

PathPostProcessing path_postprocessing = 0 

- void set_path_postprocessing(value: PathPostProcessing)
- PathPostProcessing get_path_postprocessing()

The path postprocessing applied to the raw path corridor found by the pathfinding_algorithm.

---

float path_return_max_length = 0.0 

- void set_path_return_max_length(value: float)
- float get_path_return_max_length()

The maximum allowed length of the returned path in world units. A path will be clipped when going over this length. A value of 0 or below counts as disabled.

---

float path_return_max_radius = 0.0 

- void set_path_return_max_radius(value: float)
- float get_path_return_max_radius()

The maximum allowed radius in world units that the returned path can be from the path start. The path will be clipped when going over this radius. A value of 0 or below counts as disabled.

Note: This will perform a sphere shaped clip operation on the path with the first path position being the sphere's center position.

---

float path_search_max_distance = 0.0 

- void set_path_search_max_distance(value: float)
- float get_path_search_max_distance()

The maximum distance a searched polygon can be away from the start polygon before the pathfinding cancels the search for a path to the (possibly unreachable or very far away) target position polygon. In this case the pathfinding resets and builds a path from the start polygon to the polygon that was found closest to the target position so far. A value of 0 or below counts as unlimited. In case of unlimited the pathfinding will search all polygons connected with the start polygon until either the target position polygon is found or all available polygon search options are exhausted.

---

int path_search_max_polygons = 4096 

- void set_path_search_max_polygons(value: int)
- int get_path_search_max_polygons()

The maximum number of polygons that are searched before the pathfinding cancels the search for a path to the (possibly unreachable or very far away) target position polygon. In this case the pathfinding resets and builds a path from the start polygon to the polygon that was found closest to the target position so far. A value of 0 or below counts as unlimited. In case of unlimited the pathfinding will search all polygons connected with the start polygon until either the target position polygon is found or all available polygon search options are exhausted.

---

PathfindingAlgorithm pathfinding_algorithm = 0 

- void set_pathfinding_algorithm(value: PathfindingAlgorithm)
- PathfindingAlgorithm get_pathfinding_algorithm()

The pathfinding algorithm used in the path query.

---

float simplify_epsilon = 0.0 

- void set_simplify_epsilon(value: float)
- float get_simplify_epsilon()

The path simplification amount in worlds units.

---

bool simplify_path = false 

- void set_simplify_path(value: bool)
- bool get_simplify_path()

If true a simplified version of the path will be returned with less critical path points removed. The simplification amount is controlled by simplify_epsilon. The simplification uses a variant of Ramer-Douglas-Peucker algorithm for curve point decimation.

Path simplification can be helpful to mitigate various path following issues that can arise with certain agent types and script behaviors. E.g. "steering" agents or avoidance in "open fields".

---

Vector3 start_position = Vector3(0, 0, 0) 

- void set_start_position(value: Vector3)
- Vector3 get_start_position()

The pathfinding start position in global coordinates.

---

Vector3 target_position = Vector3(0, 0, 0) 

- void set_target_position(value: Vector3)
- Vector3 get_target_position()

The pathfinding target position in global coordinates.
# NavigationPathQueryResult2D

Experimental: This class may be changed or removed in future versions.

Inherits: RefCounted < Object

Represents the result of a 2D pathfinding query.

## Description

This class stores the result of a 2D navigation path query from the NavigationServer2D.

## Tutorials

- Using NavigationPathQueryObjects

## Properties

PackedVector2Array | path | PackedVector2Array()
float | path_length | 0.0
PackedInt64Array | path_owner_ids | PackedInt64Array()
Array[RID] | path_rids | []
PackedInt32Array | path_types | PackedInt32Array()

## Methods

void | reset()

---

## Enumerations

enum PathSegmentType
PathSegmentType PATH_SEGMENT_TYPE_REGION = 0

This segment of the path goes through a region.

PathSegmentType PATH_SEGMENT_TYPE_LINK = 1

This segment of the path goes through a link.

---

## Property Descriptions

PackedVector2Array path = PackedVector2Array() 

- void set_path(value: PackedVector2Array)
- PackedVector2Array get_path()

The resulting path array from the navigation query. All path array positions are in global coordinates. Without customized query parameters this is the same path as returned by NavigationServer2D.map_get_path().

Note: The returned array is copied and any changes to it will not update the original property value. See PackedVector2Array for more details.

---

float path_length = 0.0 

- void set_path_length(value: float)
- float get_path_length()

Returns the length of the path.

---

PackedInt64Array path_owner_ids = PackedInt64Array() 

- void set_path_owner_ids(value: PackedInt64Array)
- PackedInt64Array get_path_owner_ids()

The ObjectIDs of the Objects which manage the regions and links each point of the path goes through.

Note: The returned array is copied and any changes to it will not update the original property value. See PackedInt64Array for more details.

---

Array[RID] path_rids = [] 

- void set_path_rids(value: Array[RID])
- Array[RID] get_path_rids()

The RIDs of the regions and links that each point of the path goes through.

---

PackedInt32Array path_types = PackedInt32Array() 

- void set_path_types(value: PackedInt32Array)
- PackedInt32Array get_path_types()

The type of navigation primitive (region or link) that each point of the path goes through.

Note: The returned array is copied and any changes to it will not update the original property value. See PackedInt32Array for more details.

---

## Method Descriptions

void reset() 

Reset the result object to its initial state. This is useful to reuse the object across multiple queries.
# NavigationPathQueryResult3D

Experimental: This class may be changed or removed in future versions.

Inherits: RefCounted < Object

Represents the result of a 3D pathfinding query.

## Description

This class stores the result of a 3D navigation path query from the NavigationServer3D.

## Tutorials

- Using NavigationPathQueryObjects

## Properties

PackedVector3Array | path | PackedVector3Array()
float | path_length | 0.0
PackedInt64Array | path_owner_ids | PackedInt64Array()
Array[RID] | path_rids | []
PackedInt32Array | path_types | PackedInt32Array()

## Methods

void | reset()

---

## Enumerations

enum PathSegmentType
PathSegmentType PATH_SEGMENT_TYPE_REGION = 0

This segment of the path goes through a region.

PathSegmentType PATH_SEGMENT_TYPE_LINK = 1

This segment of the path goes through a link.

---

## Property Descriptions

PackedVector3Array path = PackedVector3Array() 

- void set_path(value: PackedVector3Array)
- PackedVector3Array get_path()

The resulting path array from the navigation query. All path array positions are in global coordinates. Without customized query parameters this is the same path as returned by NavigationServer3D.map_get_path().

Note: The returned array is copied and any changes to it will not update the original property value. See PackedVector3Array for more details.

---

float path_length = 0.0 

- void set_path_length(value: float)
- float get_path_length()

Returns the length of the path.

---

PackedInt64Array path_owner_ids = PackedInt64Array() 

- void set_path_owner_ids(value: PackedInt64Array)
- PackedInt64Array get_path_owner_ids()

The ObjectIDs of the Objects which manage the regions and links each point of the path goes through.

Note: The returned array is copied and any changes to it will not update the original property value. See PackedInt64Array for more details.

---

Array[RID] path_rids = [] 

- void set_path_rids(value: Array[RID])
- Array[RID] get_path_rids()

The RIDs of the regions and links that each point of the path goes through.

---

PackedInt32Array path_types = PackedInt32Array() 

- void set_path_types(value: PackedInt32Array)
- PackedInt32Array get_path_types()

The type of navigation primitive (region or link) that each point of the path goes through.

Note: The returned array is copied and any changes to it will not update the original property value. See PackedInt32Array for more details.

---

## Method Descriptions

void reset() 

Reset the result object to its initial state. This is useful to reuse the object across multiple queries.
# NavigationServer2D

Experimental: This class may be changed or removed in future versions.

Inherits: Object

A server interface for low-level 2D navigation access.

## Description

NavigationServer2D is the server that handles navigation maps, regions and agents. It does not handle A* navigation from AStar2D or AStarGrid2D.

Maps are divided into regions, which are composed of navigation polygons. Together, they define the traversable areas in the 2D world.

Note: Most NavigationServer2D changes take effect after the next physics frame and not immediately. This includes all changes made to maps, regions or agents by navigation-related nodes in the scene tree or made through scripts.

For two regions to be connected to each other, they must share a similar edge. An edge is considered connected to another if both of its two vertices are at a distance less than edge_connection_margin to the respective other edge's vertex.

You may assign navigation layers to regions with region_set_navigation_layers(), which then can be checked upon when requesting a path with map_get_path(). This can be used to allow or deny certain areas for some objects.

To use the collision avoidance system, you may use agents. You can set an agent's target velocity, then the servers will emit a callback with a modified velocity.

Note: The collision avoidance system ignores regions. Using the modified velocity directly may move an agent outside of the traversable area. This is a limitation of the collision avoidance system, any more complex situation may require the use of the physics engine.

This server keeps tracks of any call and executes them during the sync phase. This means that you can request any change to the map, using any thread, without worrying.

## Tutorials

- Using NavigationServer
- Navigation Polygon 2D Demo [https://godotengine.org/asset-library/asset/2722]

## Methods

RID | agent_create()
bool | agent_get_avoidance_enabled(agent: RID) const
int | agent_get_avoidance_layers(agent: RID) const
int | agent_get_avoidance_mask(agent: RID) const
float | agent_get_avoidance_priority(agent: RID) const
RID | agent_get_map(agent: RID) const
int | agent_get_max_neighbors(agent: RID) const
float | agent_get_max_speed(agent: RID) const
float | agent_get_neighbor_distance(agent: RID) const
bool | agent_get_paused(agent: RID) const
Vector2 | agent_get_position(agent: RID) const
float | agent_get_radius(agent: RID) const
float | agent_get_time_horizon_agents(agent: RID) const
float | agent_get_time_horizon_obstacles(agent: RID) const
Vector2 | agent_get_velocity(agent: RID) const
bool | agent_has_avoidance_callback(agent: RID) const
bool | agent_is_map_changed(agent: RID) const
void | agent_set_avoidance_callback(agent: RID, callback: Callable)
void | agent_set_avoidance_enabled(agent: RID, enabled: bool)
void | agent_set_avoidance_layers(agent: RID, layers: int)
void | agent_set_avoidance_mask(agent: RID, mask: int)
void | agent_set_avoidance_priority(agent: RID, priority: float)
void | agent_set_map(agent: RID, map: RID)
void | agent_set_max_neighbors(agent: RID, count: int)
void | agent_set_max_speed(agent: RID, max_speed: float)
void | agent_set_neighbor_distance(agent: RID, distance: float)
void | agent_set_paused(agent: RID, paused: bool)
void | agent_set_position(agent: RID, position: Vector2)
void | agent_set_radius(agent: RID, radius: float)
void | agent_set_time_horizon_agents(agent: RID, time_horizon: float)
void | agent_set_time_horizon_obstacles(agent: RID, time_horizon: float)
void | agent_set_velocity(agent: RID, velocity: Vector2)
void | agent_set_velocity_forced(agent: RID, velocity: Vector2)
void | bake_from_source_geometry_data(navigation_polygon: NavigationPolygon, source_geometry_data: NavigationMeshSourceGeometryData2D, callback: Callable = Callable())
void | bake_from_source_geometry_data_async(navigation_polygon: NavigationPolygon, source_geometry_data: NavigationMeshSourceGeometryData2D, callback: Callable = Callable())
void | free_rid(rid: RID)
bool | get_debug_enabled() const
Array[RID] | get_maps() const
int | get_process_info(process_info: ProcessInfo) const
bool | is_baking_navigation_polygon(navigation_polygon: NavigationPolygon) const
RID | link_create()
bool | link_get_enabled(link: RID) const
Vector2 | link_get_end_position(link: RID) const
float | link_get_enter_cost(link: RID) const
int | link_get_iteration_id(link: RID) const
RID | link_get_map(link: RID) const
int | link_get_navigation_layers(link: RID) const
int | link_get_owner_id(link: RID) const
Vector2 | link_get_start_position(link: RID) const
float | link_get_travel_cost(link: RID) const
bool | link_is_bidirectional(link: RID) const
void | link_set_bidirectional(link: RID, bidirectional: bool)
void | link_set_enabled(link: RID, enabled: bool)
void | link_set_end_position(link: RID, position: Vector2)
void | link_set_enter_cost(link: RID, enter_cost: float)
void | link_set_map(link: RID, map: RID)
void | link_set_navigation_layers(link: RID, navigation_layers: int)
void | link_set_owner_id(link: RID, owner_id: int)
void | link_set_start_position(link: RID, position: Vector2)
void | link_set_travel_cost(link: RID, travel_cost: float)
RID | map_create()
void | map_force_update(map: RID)
Array[RID] | map_get_agents(map: RID) const
float | map_get_cell_size(map: RID) const
Vector2 | map_get_closest_point(map: RID, to_point: Vector2) const
RID | map_get_closest_point_owner(map: RID, to_point: Vector2) const
float | map_get_edge_connection_margin(map: RID) const
int | map_get_iteration_id(map: RID) const
float | map_get_link_connection_radius(map: RID) const
Array[RID] | map_get_links(map: RID) const
float | map_get_merge_rasterizer_cell_scale(map: RID) const
Array[RID] | map_get_obstacles(map: RID) const
PackedVector2Array | map_get_path(map: RID, origin: Vector2, destination: Vector2, optimize: bool, navigation_layers: int = 1)
Vector2 | map_get_random_point(map: RID, navigation_layers: int, uniformly: bool) const
Array[RID] | map_get_regions(map: RID) const
bool | map_get_use_async_iterations(map: RID) const
bool | map_get_use_edge_connections(map: RID) const
bool | map_is_active(map: RID) const
void | map_set_active(map: RID, active: bool)
void | map_set_cell_size(map: RID, cell_size: float)
void | map_set_edge_connection_margin(map: RID, margin: float)
void | map_set_link_connection_radius(map: RID, radius: float)
void | map_set_merge_rasterizer_cell_scale(map: RID, scale: float)
void | map_set_use_async_iterations(map: RID, enabled: bool)
void | map_set_use_edge_connections(map: RID, enabled: bool)
RID | obstacle_create()
bool | obstacle_get_avoidance_enabled(obstacle: RID) const
int | obstacle_get_avoidance_layers(obstacle: RID) const
RID | obstacle_get_map(obstacle: RID) const
bool | obstacle_get_paused(obstacle: RID) const
Vector2 | obstacle_get_position(obstacle: RID) const
float | obstacle_get_radius(obstacle: RID) const
Vector2 | obstacle_get_velocity(obstacle: RID) const
PackedVector2Array | obstacle_get_vertices(obstacle: RID) const
void | obstacle_set_avoidance_enabled(obstacle: RID, enabled: bool)
void | obstacle_set_avoidance_layers(obstacle: RID, layers: int)
void | obstacle_set_map(obstacle: RID, map: RID)
void | obstacle_set_paused(obstacle: RID, paused: bool)
void | obstacle_set_position(obstacle: RID, position: Vector2)
void | obstacle_set_radius(obstacle: RID, radius: float)
void | obstacle_set_velocity(obstacle: RID, velocity: Vector2)
void | obstacle_set_vertices(obstacle: RID, vertices: PackedVector2Array)
void | parse_source_geometry_data(navigation_polygon: NavigationPolygon, source_geometry_data: NavigationMeshSourceGeometryData2D, root_node: Node, callback: Callable = Callable())
void | query_path(parameters: NavigationPathQueryParameters2D, result: NavigationPathQueryResult2D, callback: Callable = Callable())
RID | region_create()
Rect2 | region_get_bounds(region: RID) const
Vector2 | region_get_closest_point(region: RID, to_point: Vector2) const
Vector2 | region_get_connection_pathway_end(region: RID, connection: int) const
Vector2 | region_get_connection_pathway_start(region: RID, connection: int) const
int | region_get_connections_count(region: RID) const
bool | region_get_enabled(region: RID) const
float | region_get_enter_cost(region: RID) const
int | region_get_iteration_id(region: RID) const
RID | region_get_map(region: RID) const
int | region_get_navigation_layers(region: RID) const
int | region_get_owner_id(region: RID) const
Vector2 | region_get_random_point(region: RID, navigation_layers: int, uniformly: bool) const
Transform2D | region_get_transform(region: RID) const
float | region_get_travel_cost(region: RID) const
bool | region_get_use_async_iterations(region: RID) const
bool | region_get_use_edge_connections(region: RID) const
bool | region_owns_point(region: RID, point: Vector2) const
void | region_set_enabled(region: RID, enabled: bool)
void | region_set_enter_cost(region: RID, enter_cost: float)
void | region_set_map(region: RID, map: RID)
void | region_set_navigation_layers(region: RID, navigation_layers: int)
void | region_set_navigation_polygon(region: RID, navigation_polygon: NavigationPolygon)
void | region_set_owner_id(region: RID, owner_id: int)
void | region_set_transform(region: RID, transform: Transform2D)
void | region_set_travel_cost(region: RID, travel_cost: float)
void | region_set_use_async_iterations(region: RID, enabled: bool)
void | region_set_use_edge_connections(region: RID, enabled: bool)
void | set_active(active: bool)
void | set_debug_enabled(enabled: bool)
PackedVector2Array | simplify_path(path: PackedVector2Array, epsilon: float)
RID | source_geometry_parser_create()
void | source_geometry_parser_set_callback(parser: RID, callback: Callable)

---

## Signals

avoidance_debug_changed() 

Emitted when avoidance debug settings are changed. Only available in debug builds.

---

map_changed(map: RID) 

Emitted when a navigation map is updated, when a region moves or is modified.

---

navigation_debug_changed() 

Emitted when navigation debug settings are changed. Only available in debug builds.

---

## Enumerations

enum ProcessInfo
ProcessInfo INFO_ACTIVE_MAPS = 0

Constant to get the number of active navigation maps.

ProcessInfo INFO_REGION_COUNT = 1

Constant to get the number of active navigation regions.

ProcessInfo INFO_AGENT_COUNT = 2

Constant to get the number of active navigation agents processing avoidance.

ProcessInfo INFO_LINK_COUNT = 3

Constant to get the number of active navigation links.

ProcessInfo INFO_POLYGON_COUNT = 4

Constant to get the number of navigation mesh polygons.

ProcessInfo INFO_EDGE_COUNT = 5

Constant to get the number of navigation mesh polygon edges.

ProcessInfo INFO_EDGE_MERGE_COUNT = 6

Constant to get the number of navigation mesh polygon edges that were merged due to edge key overlap.

ProcessInfo INFO_EDGE_CONNECTION_COUNT = 7

Constant to get the number of navigation mesh polygon edges that are considered connected by edge proximity.

ProcessInfo INFO_EDGE_FREE_COUNT = 8

Constant to get the number of navigation mesh polygon edges that could not be merged but may be still connected by edge proximity or with links.

ProcessInfo INFO_OBSTACLE_COUNT = 9

Constant to get the number of active navigation obstacles.

---

## Method Descriptions

RID agent_create() 

Creates the agent.

---

bool agent_get_avoidance_enabled(agent: RID) const 

Return true if the specified agent uses avoidance.

---

int agent_get_avoidance_layers(agent: RID) const 

Returns the avoidance_layers bitmask of the specified agent.

---

int agent_get_avoidance_mask(agent: RID) const 

Returns the avoidance_mask bitmask of the specified agent.

---

float agent_get_avoidance_priority(agent: RID) const 

Returns the avoidance_priority of the specified agent.

---

RID agent_get_map(agent: RID) const 

Returns the navigation map RID the requested agent is currently assigned to.

---

int agent_get_max_neighbors(agent: RID) const 

Returns the maximum number of other agents the specified agent takes into account in the navigation.

---

float agent_get_max_speed(agent: RID) const 

Returns the maximum speed of the specified agent.

---

float agent_get_neighbor_distance(agent: RID) const 

Returns the maximum distance to other agents the specified agent takes into account in the navigation.

---

bool agent_get_paused(agent: RID) const 

Returns true if the specified agent is paused.

---

Vector2 agent_get_position(agent: RID) const 

Returns the position of the specified agent in world space.

---

float agent_get_radius(agent: RID) const 

Returns the radius of the specified agent.

---

float agent_get_time_horizon_agents(agent: RID) const 

Returns the minimal amount of time for which the specified agent's velocities that are computed by the simulation are safe with respect to other agents.

---

float agent_get_time_horizon_obstacles(agent: RID) const 

Returns the minimal amount of time for which the specified agent's velocities that are computed by the simulation are safe with respect to static avoidance obstacles.

---

Vector2 agent_get_velocity(agent: RID) const 

Returns the velocity of the specified agent.

---

bool agent_has_avoidance_callback(agent: RID) const 

Return true if the specified agent has an avoidance callback.

---

bool agent_is_map_changed(agent: RID) const 

Returns true if the map got changed the previous frame.

---

void agent_set_avoidance_callback(agent: RID, callback: Callable) 

Sets the callback Callable that gets called after each avoidance processing step for the agent. The calculated safe_velocity will be dispatched with a signal to the object just before the physics calculations.

Note: Created callbacks are always processed independently of the SceneTree state as long as the agent is on a navigation map and not freed. To disable the dispatch of a callback from an agent use agent_set_avoidance_callback() again with an empty Callable.

---

void agent_set_avoidance_enabled(agent: RID, enabled: bool) 

If enabled is true, the specified agent uses avoidance.

---

void agent_set_avoidance_layers(agent: RID, layers: int) 

Set the agent's avoidance_layers bitmask.

---

void agent_set_avoidance_mask(agent: RID, mask: int) 

Set the agent's avoidance_mask bitmask.

---

void agent_set_avoidance_priority(agent: RID, priority: float) 

Set the agent's avoidance_priority with a priority between 0.0 (lowest priority) to 1.0 (highest priority).

The specified agent does not adjust the velocity for other agents that would match the avoidance_mask but have a lower avoidance_priority. This in turn makes the other agents with lower priority adjust their velocities even more to avoid collision with this agent.

---

void agent_set_map(agent: RID, map: RID) 

Puts the agent in the map.

---

void agent_set_max_neighbors(agent: RID, count: int) 

Sets the maximum number of other agents the agent takes into account in the navigation. The larger this number, the longer the running time of the simulation. If the number is too low, the simulation will not be safe.

---

void agent_set_max_speed(agent: RID, max_speed: float) 

Sets the maximum speed of the agent. Must be positive.

---

void agent_set_neighbor_distance(agent: RID, distance: float) 

Sets the maximum distance to other agents this agent takes into account in the navigation. The larger this number, the longer the running time of the simulation. If the number is too low, the simulation will not be safe.

---

void agent_set_paused(agent: RID, paused: bool) 

If paused is true the specified agent will not be processed. For example, it will not calculate avoidance velocities or receive avoidance callbacks.

---

void agent_set_position(agent: RID, position: Vector2) 

Sets the position of the agent in world space.

---

void agent_set_radius(agent: RID, radius: float) 

Sets the radius of the agent.

---

void agent_set_time_horizon_agents(agent: RID, time_horizon: float) 

The minimal amount of time for which the agent's velocities that are computed by the simulation are safe with respect to other agents. The larger this number, the sooner this agent will respond to the presence of other agents, but the less freedom this agent has in choosing its velocities. A too high value will slow down agents movement considerably. Must be positive.

---

void agent_set_time_horizon_obstacles(agent: RID, time_horizon: float) 

The minimal amount of time for which the agent's velocities that are computed by the simulation are safe with respect to static avoidance obstacles. The larger this number, the sooner this agent will respond to the presence of static avoidance obstacles, but the less freedom this agent has in choosing its velocities. A too high value will slow down agents movement considerably. Must be positive.

---

void agent_set_velocity(agent: RID, velocity: Vector2) 

Sets velocity as the new wanted velocity for the specified agent. The avoidance simulation will try to fulfill this velocity if possible but will modify it to avoid collision with other agent's and obstacles. When an agent is teleported to a new position far away use agent_set_velocity_forced() instead to reset the internal velocity state.

---

void agent_set_velocity_forced(agent: RID, velocity: Vector2) 

Replaces the internal velocity in the collision avoidance simulation with velocity for the specified agent. When an agent is teleported to a new position far away this function should be used in the same frame. If called frequently this function can get agents stuck.

---

void bake_from_source_geometry_data(navigation_polygon: NavigationPolygon, source_geometry_data: NavigationMeshSourceGeometryData2D, callback: Callable = Callable()) 

Bakes the provided navigation_polygon with the data from the provided source_geometry_data. After the process is finished the optional callback will be called.

---

void bake_from_source_geometry_data_async(navigation_polygon: NavigationPolygon, source_geometry_data: NavigationMeshSourceGeometryData2D, callback: Callable = Callable()) 

Bakes the provided navigation_polygon with the data from the provided source_geometry_data as an async task running on a background thread. After the process is finished the optional callback will be called.

---

void free_rid(rid: RID) 

Destroys the given RID.

---

bool get_debug_enabled() const 

Returns true when the NavigationServer has debug enabled.

---

Array[RID] get_maps() const 

Returns all created navigation map RIDs on the NavigationServer. This returns both 2D and 3D created navigation maps as there is technically no distinction between them.

---

int get_process_info(process_info: ProcessInfo) const 

Returns information about the current state of the NavigationServer.

---

bool is_baking_navigation_polygon(navigation_polygon: NavigationPolygon) const 

Returns true when the provided navigation polygon is being baked on a background thread.

---

RID link_create() 

Create a new link between two positions on a map.

---

bool link_get_enabled(link: RID) const 

Returns true if the specified link is enabled.

---

Vector2 link_get_end_position(link: RID) const 

Returns the ending position of this link.

---

float link_get_enter_cost(link: RID) const 

Returns the enter cost of this link.

---

int link_get_iteration_id(link: RID) const 

Returns the current iteration ID of the navigation link. Every time the navigation link changes and synchronizes, the iteration ID increases. An iteration ID of 0 means the navigation link has never synchronized.

Note: The iteration ID will wrap around to 1 after reaching its range limit.

---

RID link_get_map(link: RID) const 

Returns the navigation map RID the requested link is currently assigned to.

---

int link_get_navigation_layers(link: RID) const 

Returns the navigation layers for this link.

---

int link_get_owner_id(link: RID) const 

Returns the ObjectID of the object which manages this link.

---

Vector2 link_get_start_position(link: RID) const 

Returns the starting position of this link.

---

float link_get_travel_cost(link: RID) const 

Returns the travel cost of this link.

---

bool link_is_bidirectional(link: RID) const 

Returns whether this link can be travelled in both directions.

---

void link_set_bidirectional(link: RID, bidirectional: bool) 

Sets whether this link can be travelled in both directions.

---

void link_set_enabled(link: RID, enabled: bool) 

If enabled is true, the specified link will contribute to its current navigation map.

---

void link_set_end_position(link: RID, position: Vector2) 

Sets the exit position for the link.

---

void link_set_enter_cost(link: RID, enter_cost: float) 

Sets the enter_cost for this link.

---

void link_set_map(link: RID, map: RID) 

Sets the navigation map RID for the link.

---

void link_set_navigation_layers(link: RID, navigation_layers: int) 

Set the links's navigation layers. This allows selecting links from a path request (when using map_get_path()).

---

void link_set_owner_id(link: RID, owner_id: int) 

Set the ObjectID of the object which manages this link.

---

void link_set_start_position(link: RID, position: Vector2) 

Sets the entry position for this link.

---

void link_set_travel_cost(link: RID, travel_cost: float) 

Sets the travel_cost for this link.

---

RID map_create() 

Create a new map.

---

void map_force_update(map: RID) 

Deprecated: This method is no longer supported, as it is incompatible with asynchronous updates. It can only be used in a single-threaded context, at your own risk.

This function immediately forces synchronization of the specified navigation map RID. By default navigation maps are only synchronized at the end of each physics frame. This function can be used to immediately (re)calculate all the navigation meshes and region connections of the navigation map. This makes it possible to query a navigation path for a changed map immediately and in the same frame (multiple times if needed).

Due to technical restrictions the current NavigationServer command queue will be flushed. This means all already queued update commands for this physics frame will be executed, even those intended for other maps, regions and agents not part of the specified map. The expensive computation of the navigation meshes and region connections of a map will only be done for the specified map. Other maps will receive the normal synchronization at the end of the physics frame. Should the specified map receive changes after the forced update it will update again as well when the other maps receive their update.

Avoidance processing and dispatch of the safe_velocity signals is unaffected by this function and continues to happen for all maps and agents at the end of the physics frame.

Note: With great power comes great responsibility. This function should only be used by users that really know what they are doing and have a good reason for it. Forcing an immediate update of a navigation map requires locking the NavigationServer and flushing the entire NavigationServer command queue. Not only can this severely impact the performance of a game but it can also introduce bugs if used inappropriately without much foresight.

---

Array[RID] map_get_agents(map: RID) const 

Returns all navigation agents RIDs that are currently assigned to the requested navigation map.

---

float map_get_cell_size(map: RID) const 

Returns the map cell size used to rasterize the navigation mesh vertices.

---

Vector2 map_get_closest_point(map: RID, to_point: Vector2) const 

Returns the navigation mesh surface point closest to the provided to_point on the navigation map.

---

RID map_get_closest_point_owner(map: RID, to_point: Vector2) const 

Returns the owner region RID for the navigation mesh surface point closest to the provided to_point on the navigation map.

---

float map_get_edge_connection_margin(map: RID) const 

Returns the edge connection margin of the map. The edge connection margin is a distance used to connect two regions.

---

int map_get_iteration_id(map: RID) const 

Returns the current iteration id of the navigation map. Every time the navigation map changes and synchronizes the iteration id increases. An iteration id of 0 means the navigation map has never synchronized.

Note: The iteration id will wrap back to 1 after reaching its range limit.

---

float map_get_link_connection_radius(map: RID) const 

Returns the link connection radius of the map. This distance is the maximum range any link will search for navigation mesh polygons to connect to.

---

Array[RID] map_get_links(map: RID) const 

Returns all navigation link RIDs that are currently assigned to the requested navigation map.

---

float map_get_merge_rasterizer_cell_scale(map: RID) const 

Returns map's internal merge rasterizer cell scale.

---

Array[RID] map_get_obstacles(map: RID) const 

Returns all navigation obstacle RIDs that are currently assigned to the requested navigation map.

---

PackedVector2Array map_get_path(map: RID, origin: Vector2, destination: Vector2, optimize: bool, navigation_layers: int = 1) 

Returns the navigation path to reach the destination from the origin. navigation_layers is a bitmask of all region navigation layers that are allowed to be in the path.

---

Vector2 map_get_random_point(map: RID, navigation_layers: int, uniformly: bool) const 

Returns a random position picked from all map region polygons with matching navigation_layers.

If uniformly is true, all map regions, polygons, and faces are weighted by their surface area (slower).

If uniformly is false, just a random region and a random polygon are picked (faster).

---

Array[RID] map_get_regions(map: RID) const 

Returns all navigation regions RIDs that are currently assigned to the requested navigation map.

---

bool map_get_use_async_iterations(map: RID) const 

Returns true if the map synchronization uses an async process that runs on a background thread.

---

bool map_get_use_edge_connections(map: RID) const 

Returns whether the navigation map allows navigation regions to use edge connections to connect with other navigation regions within proximity of the navigation map edge connection margin.

---

bool map_is_active(map: RID) const 

Returns true if the map is active.

---

void map_set_active(map: RID, active: bool) 

Sets the map active.

---

void map_set_cell_size(map: RID, cell_size: float) 

Sets the map cell size used to rasterize the navigation mesh vertices. Must match with the cell size of the used navigation meshes.

---

void map_set_edge_connection_margin(map: RID, margin: float) 

Set the map edge connection margin used to weld the compatible region edges.

---

void map_set_link_connection_radius(map: RID, radius: float) 

Set the map's link connection radius used to connect links to navigation polygons.

---

void map_set_merge_rasterizer_cell_scale(map: RID, scale: float) 

Set the map's internal merge rasterizer cell scale used to control merging sensitivity.

---

void map_set_use_async_iterations(map: RID, enabled: bool) 

If enabled is true the map synchronization uses an async process that runs on a background thread.

---

void map_set_use_edge_connections(map: RID, enabled: bool) 

Set the navigation map edge connection use. If enabled is true, the navigation map allows navigation regions to use edge connections to connect with other navigation regions within proximity of the navigation map edge connection margin.

---

RID obstacle_create() 

Creates a new navigation obstacle.

---

bool obstacle_get_avoidance_enabled(obstacle: RID) const 

Returns true if the provided obstacle has avoidance enabled.

---

int obstacle_get_avoidance_layers(obstacle: RID) const 

Returns the avoidance_layers bitmask of the specified obstacle.

---

RID obstacle_get_map(obstacle: RID) const 

Returns the navigation map RID the requested obstacle is currently assigned to.

---

bool obstacle_get_paused(obstacle: RID) const 

Returns true if the specified obstacle is paused.

---

Vector2 obstacle_get_position(obstacle: RID) const 

Returns the position of the specified obstacle in world space.

---

float obstacle_get_radius(obstacle: RID) const 

Returns the radius of the specified dynamic obstacle.

---

Vector2 obstacle_get_velocity(obstacle: RID) const 

Returns the velocity of the specified dynamic obstacle.

---

PackedVector2Array obstacle_get_vertices(obstacle: RID) const 

Returns the outline vertices for the specified obstacle.

---

void obstacle_set_avoidance_enabled(obstacle: RID, enabled: bool) 

If enabled is true, the provided obstacle affects avoidance using agents.

---

void obstacle_set_avoidance_layers(obstacle: RID, layers: int) 

Set the obstacles's avoidance_layers bitmask.

---

void obstacle_set_map(obstacle: RID, map: RID) 

Sets the navigation map RID for the obstacle.

---

void obstacle_set_paused(obstacle: RID, paused: bool) 

If paused is true the specified obstacle will not be processed. For example, it will no longer affect avoidance velocities.

---

void obstacle_set_position(obstacle: RID, position: Vector2) 

Sets the position of the obstacle in world space.

---

void obstacle_set_radius(obstacle: RID, radius: float) 

Sets the radius of the dynamic obstacle.

---

void obstacle_set_velocity(obstacle: RID, velocity: Vector2) 

Sets velocity of the dynamic obstacle. Allows other agents to better predict the movement of the dynamic obstacle. Only works in combination with the radius of the obstacle.

---

void obstacle_set_vertices(obstacle: RID, vertices: PackedVector2Array) 

Sets the outline vertices for the obstacle. If the vertices are winded in clockwise order agents will be pushed in by the obstacle, else they will be pushed out.

---

void parse_source_geometry_data(navigation_polygon: NavigationPolygon, source_geometry_data: NavigationMeshSourceGeometryData2D, root_node: Node, callback: Callable = Callable()) 

Parses the SceneTree for source geometry according to the properties of navigation_polygon. Updates the provided source_geometry_data resource with the resulting data. The resource can then be used to bake a navigation mesh with bake_from_source_geometry_data(). After the process is finished the optional callback will be called.

Note: This function needs to run on the main thread or with a deferred call as the SceneTree is not thread-safe.

Performance: While convenient, reading data arrays from Mesh resources can affect the frame rate negatively. The data needs to be received from the GPU, stalling the RenderingServer in the process. For performance prefer the use of e.g. collision shapes or creating the data arrays entirely in code.

---

void query_path(parameters: NavigationPathQueryParameters2D, result: NavigationPathQueryResult2D, callback: Callable = Callable()) 

Queries a path in a given navigation map. Start and target position and other parameters are defined through NavigationPathQueryParameters2D. Updates the provided NavigationPathQueryResult2D result object with the path among other results requested by the query. After the process is finished the optional callback will be called.

---

RID region_create() 

Creates a new region.

---

Rect2 region_get_bounds(region: RID) const 

Returns the axis-aligned rectangle for the region's transformed navigation mesh.

---

Vector2 region_get_closest_point(region: RID, to_point: Vector2) const 

Returns the navigation mesh surface point closest to the provided to_point on the navigation region.

---

Vector2 region_get_connection_pathway_end(region: RID, connection: int) const 

Returns the ending point of a connection door. connection is an index between 0 and the return value of region_get_connections_count().

---

Vector2 region_get_connection_pathway_start(region: RID, connection: int) const 

Returns the starting point of a connection door. connection is an index between 0 and the return value of region_get_connections_count().

---

int region_get_connections_count(region: RID) const 

Returns how many connections this region has with other regions in the map.

---

bool region_get_enabled(region: RID) const 

Returns true if the specified region is enabled.

---

float region_get_enter_cost(region: RID) const 

Returns the enter cost of this region.

---

int region_get_iteration_id(region: RID) const 

Returns the current iteration ID of the navigation region. Every time the navigation region changes and synchronizes, the iteration ID increases. An iteration ID of 0 means the navigation region has never synchronized.

Note: The iteration ID will wrap around to 1 after reaching its range limit.

---

RID region_get_map(region: RID) const 

Returns the navigation map RID the requested region is currently assigned to.

---

int region_get_navigation_layers(region: RID) const 

Returns the region's navigation layers.

---

int region_get_owner_id(region: RID) const 

Returns the ObjectID of the object which manages this region.

---

Vector2 region_get_random_point(region: RID, navigation_layers: int, uniformly: bool) const 

Returns a random position picked from all region polygons with matching navigation_layers.

If uniformly is true, all region polygons and faces are weighted by their surface area (slower).

If uniformly is false, just a random polygon and face is picked (faster).

---

Transform2D region_get_transform(region: RID) const 

Returns the global transformation of this region.

---

float region_get_travel_cost(region: RID) const 

Returns the travel cost of this region.

---

bool region_get_use_async_iterations(region: RID) const 

Returns true if the region uses an async synchronization process that runs on a background thread.

---

bool region_get_use_edge_connections(region: RID) const 

Returns whether the navigation region is set to use edge connections to connect with other navigation regions within proximity of the navigation map edge connection margin.

---

bool region_owns_point(region: RID, point: Vector2) const 

Returns true if the provided point in world space is currently owned by the provided navigation region. Owned in this context means that one of the region's navigation mesh polygon faces has a possible position at the closest distance to this point compared to all other navigation meshes from other navigation regions that are also registered on the navigation map of the provided region.

If multiple navigation meshes have positions at equal distance the navigation region whose polygons are processed first wins the ownership. Polygons are processed in the same order that navigation regions were registered on the NavigationServer.

Note: If navigation meshes from different navigation regions overlap (which should be avoided in general) the result might not be what is expected.

---

void region_set_enabled(region: RID, enabled: bool) 

If enabled is true the specified region will contribute to its current navigation map.

---

void region_set_enter_cost(region: RID, enter_cost: float) 

Sets the enter_cost for this region.

---

void region_set_map(region: RID, map: RID) 

Sets the map for the region.

---

void region_set_navigation_layers(region: RID, navigation_layers: int) 

Set the region's navigation layers. This allows selecting regions from a path request (when using map_get_path()).

---

void region_set_navigation_polygon(region: RID, navigation_polygon: NavigationPolygon) 

Sets the navigation_polygon for the region.

---

void region_set_owner_id(region: RID, owner_id: int) 

Set the ObjectID of the object which manages this region.

---

void region_set_transform(region: RID, transform: Transform2D) 

Sets the global transformation for the region.

---

void region_set_travel_cost(region: RID, travel_cost: float) 

Sets the travel_cost for this region.

---

void region_set_use_async_iterations(region: RID, enabled: bool) 

If enabled is true the region uses an async synchronization process that runs on a background thread.

---

void region_set_use_edge_connections(region: RID, enabled: bool) 

If enabled is true, the navigation region will use edge connections to connect with other navigation regions within proximity of the navigation map edge connection margin.

---

void set_active(active: bool) 

Control activation of this server.

---

void set_debug_enabled(enabled: bool) 

If true enables debug mode on the NavigationServer.

---

PackedVector2Array simplify_path(path: PackedVector2Array, epsilon: float) 

Returns a simplified version of path with less critical path points removed. The simplification amount is in worlds units and controlled by epsilon. The simplification uses a variant of Ramer-Douglas-Peucker algorithm for curve point decimation.

Path simplification can be helpful to mitigate various path following issues that can arise with certain agent types and script behaviors. E.g. "steering" agents or avoidance in "open fields".

---

RID source_geometry_parser_create() 

Creates a new source geometry parser. If a Callable is set for the parser with source_geometry_parser_set_callback() the callback will be called for every single node that gets parsed whenever parse_source_geometry_data() is used.

---

void source_geometry_parser_set_callback(parser: RID, callback: Callable) 

Sets the callback Callable for the specific source geometry parser. The Callable will receive a call with the following parameters:

- navigation_mesh - The NavigationPolygon reference used to define the parse settings. Do NOT edit or add directly to the navigation mesh.
- source_geometry_data - The NavigationMeshSourceGeometryData2D reference. Add custom source geometry for navigation mesh baking to this object.
- node - The Node that is parsed.
# NavigationServer2DManager

Inherits: Object

A singleton for managing NavigationServer2D implementations.

## Description

NavigationServer2DManager is the API for registering NavigationServer2D implementations and setting the default implementation.

Note: It is not possible to switch servers at runtime. This class is only used on startup at the server initialization level.

## Methods

void | register_server(name: String, create_callback: Callable)
void | set_default_server(name: String, priority: int)

---

## Method Descriptions

void register_server(name: String, create_callback: Callable) 

Registers a NavigationServer2D implementation by passing a name and a Callable that returns a NavigationServer2D object.

---

void set_default_server(name: String, priority: int) 

Sets the default NavigationServer2D implementation to the one identified by name, if priority is greater than the priority of the current default implementation.
# NavigationServer3D

Experimental: This class may be changed or removed in future versions.

Inherits: Object

A server interface for low-level 3D navigation access.

## Description

NavigationServer3D is the server that handles navigation maps, regions and agents. It does not handle A* navigation from AStar3D.

Maps are divided into regions, which are composed of navigation meshes. Together, they define the navigable areas in the 3D world.

Note: Most NavigationServer3D changes take effect after the next physics frame and not immediately. This includes all changes made to maps, regions or agents by navigation-related nodes in the scene tree or made through scripts.

For two regions to be connected to each other, they must share a similar edge. An edge is considered connected to another if both of its two vertices are at a distance less than edge_connection_margin to the respective other edge's vertex.

You may assign navigation layers to regions with region_set_navigation_layers(), which then can be checked upon when requesting a path with map_get_path(). This can be used to allow or deny certain areas for some objects.

To use the collision avoidance system, you may use agents. You can set an agent's target velocity, then the servers will emit a callback with a modified velocity.

Note: The collision avoidance system ignores regions. Using the modified velocity directly may move an agent outside of the traversable area. This is a limitation of the collision avoidance system, any more complex situation may require the use of the physics engine.

This server keeps tracks of any call and executes them during the sync phase. This means that you can request any change to the map, using any thread, without worrying.

## Tutorials

- Using NavigationServer
- 3D Navigation Demo [https://godotengine.org/asset-library/asset/2743]

## Methods

RID | agent_create()
bool | agent_get_avoidance_enabled(agent: RID) const
int | agent_get_avoidance_layers(agent: RID) const
int | agent_get_avoidance_mask(agent: RID) const
float | agent_get_avoidance_priority(agent: RID) const
float | agent_get_height(agent: RID) const
RID | agent_get_map(agent: RID) const
int | agent_get_max_neighbors(agent: RID) const
float | agent_get_max_speed(agent: RID) const
float | agent_get_neighbor_distance(agent: RID) const
bool | agent_get_paused(agent: RID) const
Vector3 | agent_get_position(agent: RID) const
float | agent_get_radius(agent: RID) const
float | agent_get_time_horizon_agents(agent: RID) const
float | agent_get_time_horizon_obstacles(agent: RID) const
bool | agent_get_use_3d_avoidance(agent: RID) const
Vector3 | agent_get_velocity(agent: RID) const
bool | agent_has_avoidance_callback(agent: RID) const
bool | agent_is_map_changed(agent: RID) const
void | agent_set_avoidance_callback(agent: RID, callback: Callable)
void | agent_set_avoidance_enabled(agent: RID, enabled: bool)
void | agent_set_avoidance_layers(agent: RID, layers: int)
void | agent_set_avoidance_mask(agent: RID, mask: int)
void | agent_set_avoidance_priority(agent: RID, priority: float)
void | agent_set_height(agent: RID, height: float)
void | agent_set_map(agent: RID, map: RID)
void | agent_set_max_neighbors(agent: RID, count: int)
void | agent_set_max_speed(agent: RID, max_speed: float)
void | agent_set_neighbor_distance(agent: RID, distance: float)
void | agent_set_paused(agent: RID, paused: bool)
void | agent_set_position(agent: RID, position: Vector3)
void | agent_set_radius(agent: RID, radius: float)
void | agent_set_time_horizon_agents(agent: RID, time_horizon: float)
void | agent_set_time_horizon_obstacles(agent: RID, time_horizon: float)
void | agent_set_use_3d_avoidance(agent: RID, enabled: bool)
void | agent_set_velocity(agent: RID, velocity: Vector3)
void | agent_set_velocity_forced(agent: RID, velocity: Vector3)
void | bake_from_source_geometry_data(navigation_mesh: NavigationMesh, source_geometry_data: NavigationMeshSourceGeometryData3D, callback: Callable = Callable())
void | bake_from_source_geometry_data_async(navigation_mesh: NavigationMesh, source_geometry_data: NavigationMeshSourceGeometryData3D, callback: Callable = Callable())
void | free_rid(rid: RID)
bool | get_debug_enabled() const
Array[RID] | get_maps() const
int | get_process_info(process_info: ProcessInfo) const
bool | is_baking_navigation_mesh(navigation_mesh: NavigationMesh) const
RID | link_create()
bool | link_get_enabled(link: RID) const
Vector3 | link_get_end_position(link: RID) const
float | link_get_enter_cost(link: RID) const
int | link_get_iteration_id(link: RID) const
RID | link_get_map(link: RID) const
int | link_get_navigation_layers(link: RID) const
int | link_get_owner_id(link: RID) const
Vector3 | link_get_start_position(link: RID) const
float | link_get_travel_cost(link: RID) const
bool | link_is_bidirectional(link: RID) const
void | link_set_bidirectional(link: RID, bidirectional: bool)
void | link_set_enabled(link: RID, enabled: bool)
void | link_set_end_position(link: RID, position: Vector3)
void | link_set_enter_cost(link: RID, enter_cost: float)
void | link_set_map(link: RID, map: RID)
void | link_set_navigation_layers(link: RID, navigation_layers: int)
void | link_set_owner_id(link: RID, owner_id: int)
void | link_set_start_position(link: RID, position: Vector3)
void | link_set_travel_cost(link: RID, travel_cost: float)
RID | map_create()
void | map_force_update(map: RID)
Array[RID] | map_get_agents(map: RID) const
float | map_get_cell_height(map: RID) const
float | map_get_cell_size(map: RID) const
Vector3 | map_get_closest_point(map: RID, to_point: Vector3) const
Vector3 | map_get_closest_point_normal(map: RID, to_point: Vector3) const
RID | map_get_closest_point_owner(map: RID, to_point: Vector3) const
Vector3 | map_get_closest_point_to_segment(map: RID, start: Vector3, end: Vector3, use_collision: bool = false) const
float | map_get_edge_connection_margin(map: RID) const
int | map_get_iteration_id(map: RID) const
float | map_get_link_connection_radius(map: RID) const
Array[RID] | map_get_links(map: RID) const
float | map_get_merge_rasterizer_cell_scale(map: RID) const
Array[RID] | map_get_obstacles(map: RID) const
PackedVector3Array | map_get_path(map: RID, origin: Vector3, destination: Vector3, optimize: bool, navigation_layers: int = 1)
Vector3 | map_get_random_point(map: RID, navigation_layers: int, uniformly: bool) const
Array[RID] | map_get_regions(map: RID) const
Vector3 | map_get_up(map: RID) const
bool | map_get_use_async_iterations(map: RID) const
bool | map_get_use_edge_connections(map: RID) const
bool | map_is_active(map: RID) const
void | map_set_active(map: RID, active: bool)
void | map_set_cell_height(map: RID, cell_height: float)
void | map_set_cell_size(map: RID, cell_size: float)
void | map_set_edge_connection_margin(map: RID, margin: float)
void | map_set_link_connection_radius(map: RID, radius: float)
void | map_set_merge_rasterizer_cell_scale(map: RID, scale: float)
void | map_set_up(map: RID, up: Vector3)
void | map_set_use_async_iterations(map: RID, enabled: bool)
void | map_set_use_edge_connections(map: RID, enabled: bool)
RID | obstacle_create()
bool | obstacle_get_avoidance_enabled(obstacle: RID) const
int | obstacle_get_avoidance_layers(obstacle: RID) const
float | obstacle_get_height(obstacle: RID) const
RID | obstacle_get_map(obstacle: RID) const
bool | obstacle_get_paused(obstacle: RID) const
Vector3 | obstacle_get_position(obstacle: RID) const
float | obstacle_get_radius(obstacle: RID) const
bool | obstacle_get_use_3d_avoidance(obstacle: RID) const
Vector3 | obstacle_get_velocity(obstacle: RID) const
PackedVector3Array | obstacle_get_vertices(obstacle: RID) const
void | obstacle_set_avoidance_enabled(obstacle: RID, enabled: bool)
void | obstacle_set_avoidance_layers(obstacle: RID, layers: int)
void | obstacle_set_height(obstacle: RID, height: float)
void | obstacle_set_map(obstacle: RID, map: RID)
void | obstacle_set_paused(obstacle: RID, paused: bool)
void | obstacle_set_position(obstacle: RID, position: Vector3)
void | obstacle_set_radius(obstacle: RID, radius: float)
void | obstacle_set_use_3d_avoidance(obstacle: RID, enabled: bool)
void | obstacle_set_velocity(obstacle: RID, velocity: Vector3)
void | obstacle_set_vertices(obstacle: RID, vertices: PackedVector3Array)
void | parse_source_geometry_data(navigation_mesh: NavigationMesh, source_geometry_data: NavigationMeshSourceGeometryData3D, root_node: Node, callback: Callable = Callable())
void | query_path(parameters: NavigationPathQueryParameters3D, result: NavigationPathQueryResult3D, callback: Callable = Callable())
void | region_bake_navigation_mesh(navigation_mesh: NavigationMesh, root_node: Node)
RID | region_create()
AABB | region_get_bounds(region: RID) const
Vector3 | region_get_closest_point(region: RID, to_point: Vector3) const
Vector3 | region_get_closest_point_normal(region: RID, to_point: Vector3) const
Vector3 | region_get_closest_point_to_segment(region: RID, start: Vector3, end: Vector3, use_collision: bool = false) const
Vector3 | region_get_connection_pathway_end(region: RID, connection: int) const
Vector3 | region_get_connection_pathway_start(region: RID, connection: int) const
int | region_get_connections_count(region: RID) const
bool | region_get_enabled(region: RID) const
float | region_get_enter_cost(region: RID) const
int | region_get_iteration_id(region: RID) const
RID | region_get_map(region: RID) const
int | region_get_navigation_layers(region: RID) const
int | region_get_owner_id(region: RID) const
Vector3 | region_get_random_point(region: RID, navigation_layers: int, uniformly: bool) const
Transform3D | region_get_transform(region: RID) const
float | region_get_travel_cost(region: RID) const
bool | region_get_use_async_iterations(region: RID) const
bool | region_get_use_edge_connections(region: RID) const
bool | region_owns_point(region: RID, point: Vector3) const
void | region_set_enabled(region: RID, enabled: bool)
void | region_set_enter_cost(region: RID, enter_cost: float)
void | region_set_map(region: RID, map: RID)
void | region_set_navigation_layers(region: RID, navigation_layers: int)
void | region_set_navigation_mesh(region: RID, navigation_mesh: NavigationMesh)
void | region_set_owner_id(region: RID, owner_id: int)
void | region_set_transform(region: RID, transform: Transform3D)
void | region_set_travel_cost(region: RID, travel_cost: float)
void | region_set_use_async_iterations(region: RID, enabled: bool)
void | region_set_use_edge_connections(region: RID, enabled: bool)
void | set_active(active: bool)
void | set_debug_enabled(enabled: bool)
PackedVector3Array | simplify_path(path: PackedVector3Array, epsilon: float)
RID | source_geometry_parser_create()
void | source_geometry_parser_set_callback(parser: RID, callback: Callable)

---

## Signals

avoidance_debug_changed() 

Emitted when avoidance debug settings are changed. Only available in debug builds.

---

map_changed(map: RID) 

Emitted when a navigation map is updated, when a region moves or is modified.

---

navigation_debug_changed() 

Emitted when navigation debug settings are changed. Only available in debug builds.

---

## Enumerations

enum ProcessInfo
ProcessInfo INFO_ACTIVE_MAPS = 0

Constant to get the number of active navigation maps.

ProcessInfo INFO_REGION_COUNT = 1

Constant to get the number of active navigation regions.

ProcessInfo INFO_AGENT_COUNT = 2

Constant to get the number of active navigation agents processing avoidance.

ProcessInfo INFO_LINK_COUNT = 3

Constant to get the number of active navigation links.

ProcessInfo INFO_POLYGON_COUNT = 4

Constant to get the number of navigation mesh polygons.

ProcessInfo INFO_EDGE_COUNT = 5

Constant to get the number of navigation mesh polygon edges.

ProcessInfo INFO_EDGE_MERGE_COUNT = 6

Constant to get the number of navigation mesh polygon edges that were merged due to edge key overlap.

ProcessInfo INFO_EDGE_CONNECTION_COUNT = 7

Constant to get the number of navigation mesh polygon edges that are considered connected by edge proximity.

ProcessInfo INFO_EDGE_FREE_COUNT = 8

Constant to get the number of navigation mesh polygon edges that could not be merged but may be still connected by edge proximity or with links.

ProcessInfo INFO_OBSTACLE_COUNT = 9

Constant to get the number of active navigation obstacles.

---

## Method Descriptions

RID agent_create() 

Creates the agent.

---

bool agent_get_avoidance_enabled(agent: RID) const 

Returns true if the provided agent has avoidance enabled.

---

int agent_get_avoidance_layers(agent: RID) const 

Returns the avoidance_layers bitmask of the specified agent.

---

int agent_get_avoidance_mask(agent: RID) const 

Returns the avoidance_mask bitmask of the specified agent.

---

float agent_get_avoidance_priority(agent: RID) const 

Returns the avoidance_priority of the specified agent.

---

float agent_get_height(agent: RID) const 

Returns the height of the specified agent.

---

RID agent_get_map(agent: RID) const 

Returns the navigation map RID the requested agent is currently assigned to.

---

int agent_get_max_neighbors(agent: RID) const 

Returns the maximum number of other agents the specified agent takes into account in the navigation.

---

float agent_get_max_speed(agent: RID) const 

Returns the maximum speed of the specified agent.

---

float agent_get_neighbor_distance(agent: RID) const 

Returns the maximum distance to other agents the specified agent takes into account in the navigation.

---

bool agent_get_paused(agent: RID) const 

Returns true if the specified agent is paused.

---

Vector3 agent_get_position(agent: RID) const 

Returns the position of the specified agent in world space.

---

float agent_get_radius(agent: RID) const 

Returns the radius of the specified agent.

---

float agent_get_time_horizon_agents(agent: RID) const 

Returns the minimal amount of time for which the specified agent's velocities that are computed by the simulation are safe with respect to other agents.

---

float agent_get_time_horizon_obstacles(agent: RID) const 

Returns the minimal amount of time for which the specified agent's velocities that are computed by the simulation are safe with respect to static avoidance obstacles.

---

bool agent_get_use_3d_avoidance(agent: RID) const 

Returns true if the provided agent uses avoidance in 3D space Vector3(x,y,z) instead of horizontal 2D Vector2(x,y) / Vector3(x,0.0,z).

---

Vector3 agent_get_velocity(agent: RID) const 

Returns the velocity of the specified agent.

---

bool agent_has_avoidance_callback(agent: RID) const 

Return true if the specified agent has an avoidance callback.

---

bool agent_is_map_changed(agent: RID) const 

Returns true if the map got changed the previous frame.

---

void agent_set_avoidance_callback(agent: RID, callback: Callable) 

Sets the callback Callable that gets called after each avoidance processing step for the agent. The calculated safe_velocity will be dispatched with a signal to the object just before the physics calculations.

Note: Created callbacks are always processed independently of the SceneTree state as long as the agent is on a navigation map and not freed. To disable the dispatch of a callback from an agent use agent_set_avoidance_callback() again with an empty Callable.

---

void agent_set_avoidance_enabled(agent: RID, enabled: bool) 

If enabled is true, the provided agent calculates avoidance.

---

void agent_set_avoidance_layers(agent: RID, layers: int) 

Set the agent's avoidance_layers bitmask.

---

void agent_set_avoidance_mask(agent: RID, mask: int) 

Set the agent's avoidance_mask bitmask.

---

void agent_set_avoidance_priority(agent: RID, priority: float) 

Set the agent's avoidance_priority with a priority between 0.0 (lowest priority) to 1.0 (highest priority).

The specified agent does not adjust the velocity for other agents that would match the avoidance_mask but have a lower avoidance_priority. This in turn makes the other agents with lower priority adjust their velocities even more to avoid collision with this agent.

---

void agent_set_height(agent: RID, height: float) 

Updates the provided agent height.

---

void agent_set_map(agent: RID, map: RID) 

Puts the agent in the map.

---

void agent_set_max_neighbors(agent: RID, count: int) 

Sets the maximum number of other agents the agent takes into account in the navigation. The larger this number, the longer the running time of the simulation. If the number is too low, the simulation will not be safe.

---

void agent_set_max_speed(agent: RID, max_speed: float) 

Sets the maximum speed of the agent. Must be positive.

---

void agent_set_neighbor_distance(agent: RID, distance: float) 

Sets the maximum distance to other agents this agent takes into account in the navigation. The larger this number, the longer the running time of the simulation. If the number is too low, the simulation will not be safe.

---

void agent_set_paused(agent: RID, paused: bool) 

If paused is true the specified agent will not be processed. For example, it will not calculate avoidance velocities or receive avoidance callbacks.

---

void agent_set_position(agent: RID, position: Vector3) 

Sets the position of the agent in world space.

---

void agent_set_radius(agent: RID, radius: float) 

Sets the radius of the agent.

---

void agent_set_time_horizon_agents(agent: RID, time_horizon: float) 

The minimal amount of time for which the agent's velocities that are computed by the simulation are safe with respect to other agents. The larger this number, the sooner this agent will respond to the presence of other agents, but the less freedom this agent has in choosing its velocities. A too high value will slow down agents movement considerably. Must be positive.

---

void agent_set_time_horizon_obstacles(agent: RID, time_horizon: float) 

The minimal amount of time for which the agent's velocities that are computed by the simulation are safe with respect to static avoidance obstacles. The larger this number, the sooner this agent will respond to the presence of static avoidance obstacles, but the less freedom this agent has in choosing its velocities. A too high value will slow down agents movement considerably. Must be positive.

---

void agent_set_use_3d_avoidance(agent: RID, enabled: bool) 

Sets if the agent uses the 2D avoidance or the 3D avoidance while avoidance is enabled.

If true the agent calculates avoidance velocities in 3D for the xyz-axis, e.g. for games that take place in air, underwater or space. The 3D using agent only avoids other 3D avoidance using agent's. The 3D using agent only reacts to radius based avoidance obstacles. The 3D using agent ignores any vertices based obstacles. The 3D using agent only avoids other 3D using agent's.

If false the agent calculates avoidance velocities in 2D along the xz-axis ignoring the y-axis. The 2D using agent only avoids other 2D avoidance using agent's. The 2D using agent reacts to radius avoidance obstacles. The 2D using agent reacts to vertices based avoidance obstacles. The 2D using agent only avoids other 2D using agent's. 2D using agents will ignore other 2D using agents or obstacles that are below their current position or above their current position including the agents height in 2D avoidance.

---

void agent_set_velocity(agent: RID, velocity: Vector3) 

Sets velocity as the new wanted velocity for the specified agent. The avoidance simulation will try to fulfill this velocity if possible but will modify it to avoid collision with other agent's and obstacles. When an agent is teleported to a new position use agent_set_velocity_forced() as well to reset the internal simulation velocity.

---

void agent_set_velocity_forced(agent: RID, velocity: Vector3) 

Replaces the internal velocity in the collision avoidance simulation with velocity for the specified agent. When an agent is teleported to a new position this function should be used in the same frame. If called frequently this function can get agents stuck.

---

void bake_from_source_geometry_data(navigation_mesh: NavigationMesh, source_geometry_data: NavigationMeshSourceGeometryData3D, callback: Callable = Callable()) 

Bakes the provided navigation_mesh with the data from the provided source_geometry_data. After the process is finished the optional callback will be called.

---

void bake_from_source_geometry_data_async(navigation_mesh: NavigationMesh, source_geometry_data: NavigationMeshSourceGeometryData3D, callback: Callable = Callable()) 

Bakes the provided navigation_mesh with the data from the provided source_geometry_data as an async task running on a background thread. After the process is finished the optional callback will be called.

---

void free_rid(rid: RID) 

Destroys the given RID.

---

bool get_debug_enabled() const 

Returns true when the NavigationServer has debug enabled.

---

Array[RID] get_maps() const 

Returns all created navigation map RIDs on the NavigationServer. This returns both 2D and 3D created navigation maps as there is technically no distinction between them.

---

int get_process_info(process_info: ProcessInfo) const 

Returns information about the current state of the NavigationServer.

---

bool is_baking_navigation_mesh(navigation_mesh: NavigationMesh) const 

Returns true when the provided navigation mesh is being baked on a background thread.

---

RID link_create() 

Create a new link between two positions on a map.

---

bool link_get_enabled(link: RID) const 

Returns true if the specified link is enabled.

---

Vector3 link_get_end_position(link: RID) const 

Returns the ending position of this link.

---

float link_get_enter_cost(link: RID) const 

Returns the enter cost of this link.

---

int link_get_iteration_id(link: RID) const 

Returns the current iteration ID of the navigation link. Every time the navigation link changes and synchronizes, the iteration ID increases. An iteration ID of 0 means the navigation link has never synchronized.

Note: The iteration ID will wrap around to 1 after reaching its range limit.

---

RID link_get_map(link: RID) const 

Returns the navigation map RID the requested link is currently assigned to.

---

int link_get_navigation_layers(link: RID) const 

Returns the navigation layers for this link.

---

int link_get_owner_id(link: RID) const 

Returns the ObjectID of the object which manages this link.

---

Vector3 link_get_start_position(link: RID) const 

Returns the starting position of this link.

---

float link_get_travel_cost(link: RID) const 

Returns the travel cost of this link.

---

bool link_is_bidirectional(link: RID) const 

Returns whether this link can be travelled in both directions.

---

void link_set_bidirectional(link: RID, bidirectional: bool) 

Sets whether this link can be travelled in both directions.

---

void link_set_enabled(link: RID, enabled: bool) 

If enabled is true, the specified link will contribute to its current navigation map.

---

void link_set_end_position(link: RID, position: Vector3) 

Sets the exit position for the link.

---

void link_set_enter_cost(link: RID, enter_cost: float) 

Sets the enter_cost for this link.

---

void link_set_map(link: RID, map: RID) 

Sets the navigation map RID for the link.

---

void link_set_navigation_layers(link: RID, navigation_layers: int) 

Set the links's navigation layers. This allows selecting links from a path request (when using map_get_path()).

---

void link_set_owner_id(link: RID, owner_id: int) 

Set the ObjectID of the object which manages this link.

---

void link_set_start_position(link: RID, position: Vector3) 

Sets the entry position for this link.

---

void link_set_travel_cost(link: RID, travel_cost: float) 

Sets the travel_cost for this link.

---

RID map_create() 

Create a new map.

---

void map_force_update(map: RID) 

Deprecated: This method is no longer supported, as it is incompatible with asynchronous updates. It can only be used in a single-threaded context, at your own risk.

This function immediately forces synchronization of the specified navigation map RID. By default navigation maps are only synchronized at the end of each physics frame. This function can be used to immediately (re)calculate all the navigation meshes and region connections of the navigation map. This makes it possible to query a navigation path for a changed map immediately and in the same frame (multiple times if needed).

Due to technical restrictions the current NavigationServer command queue will be flushed. This means all already queued update commands for this physics frame will be executed, even those intended for other maps, regions and agents not part of the specified map. The expensive computation of the navigation meshes and region connections of a map will only be done for the specified map. Other maps will receive the normal synchronization at the end of the physics frame. Should the specified map receive changes after the forced update it will update again as well when the other maps receive their update.

Avoidance processing and dispatch of the safe_velocity signals is unaffected by this function and continues to happen for all maps and agents at the end of the physics frame.

Note: With great power comes great responsibility. This function should only be used by users that really know what they are doing and have a good reason for it. Forcing an immediate update of a navigation map requires locking the NavigationServer and flushing the entire NavigationServer command queue. Not only can this severely impact the performance of a game but it can also introduce bugs if used inappropriately without much foresight.

---

Array[RID] map_get_agents(map: RID) const 

Returns all navigation agents RIDs that are currently assigned to the requested navigation map.

---

float map_get_cell_height(map: RID) const 

Returns the map cell height used to rasterize the navigation mesh vertices on the Y axis.

---

float map_get_cell_size(map: RID) const 

Returns the map cell size used to rasterize the navigation mesh vertices on the XZ plane.

---

Vector3 map_get_closest_point(map: RID, to_point: Vector3) const 

Returns the navigation mesh surface point closest to the provided to_point on the navigation map.

---

Vector3 map_get_closest_point_normal(map: RID, to_point: Vector3) const 

Returns the navigation mesh surface normal closest to the provided to_point on the navigation map.

---

RID map_get_closest_point_owner(map: RID, to_point: Vector3) const 

Returns the owner region RID for the navigation mesh surface point closest to the provided to_point on the navigation map.

---

Vector3 map_get_closest_point_to_segment(map: RID, start: Vector3, end: Vector3, use_collision: bool = false) const 

Returns the navigation mesh surface point closest to the provided start and end segment on the navigation map.

If use_collision is true, a closest point test is only done when the segment intersects with the navigation mesh surface.

---

float map_get_edge_connection_margin(map: RID) const 

Returns the edge connection margin of the map. This distance is the minimum vertex distance needed to connect two edges from different regions.

---

int map_get_iteration_id(map: RID) const 

Returns the current iteration id of the navigation map. Every time the navigation map changes and synchronizes the iteration id increases. An iteration id of 0 means the navigation map has never synchronized.

Note: The iteration id will wrap back to 1 after reaching its range limit.

---

float map_get_link_connection_radius(map: RID) const 

Returns the link connection radius of the map. This distance is the maximum range any link will search for navigation mesh polygons to connect to.

---

Array[RID] map_get_links(map: RID) const 

Returns all navigation link RIDs that are currently assigned to the requested navigation map.

---

float map_get_merge_rasterizer_cell_scale(map: RID) const 

Returns map's internal merge rasterizer cell scale.

---

Array[RID] map_get_obstacles(map: RID) const 

Returns all navigation obstacle RIDs that are currently assigned to the requested navigation map.

---

PackedVector3Array map_get_path(map: RID, origin: Vector3, destination: Vector3, optimize: bool, navigation_layers: int = 1) 

Returns the navigation path to reach the destination from the origin. navigation_layers is a bitmask of all region navigation layers that are allowed to be in the path.

---

Vector3 map_get_random_point(map: RID, navigation_layers: int, uniformly: bool) const 

Returns a random position picked from all map region polygons with matching navigation_layers.

If uniformly is true, all map regions, polygons, and faces are weighted by their surface area (slower).

If uniformly is false, just a random region and a random polygon are picked (faster).

---

Array[RID] map_get_regions(map: RID) const 

Returns all navigation regions RIDs that are currently assigned to the requested navigation map.

---

Vector3 map_get_up(map: RID) const 

Returns the map's up direction.

---

bool map_get_use_async_iterations(map: RID) const 

Returns true if the map synchronization uses an async process that runs on a background thread.

---

bool map_get_use_edge_connections(map: RID) const 

Returns true if the navigation map allows navigation regions to use edge connections to connect with other navigation regions within proximity of the navigation map edge connection margin.

---

bool map_is_active(map: RID) const 

Returns true if the map is active.

---

void map_set_active(map: RID, active: bool) 

Sets the map active.

---

void map_set_cell_height(map: RID, cell_height: float) 

Sets the map cell height used to rasterize the navigation mesh vertices on the Y axis. Must match with the cell height of the used navigation meshes.

---

void map_set_cell_size(map: RID, cell_size: float) 

Sets the map cell size used to rasterize the navigation mesh vertices on the XZ plane. Must match with the cell size of the used navigation meshes.

---

void map_set_edge_connection_margin(map: RID, margin: float) 

Set the map edge connection margin used to weld the compatible region edges.

---

void map_set_link_connection_radius(map: RID, radius: float) 

Set the map's link connection radius used to connect links to navigation polygons.

---

void map_set_merge_rasterizer_cell_scale(map: RID, scale: float) 

Set the map's internal merge rasterizer cell scale used to control merging sensitivity.

---

void map_set_up(map: RID, up: Vector3) 

Sets the map up direction.

---

void map_set_use_async_iterations(map: RID, enabled: bool) 

If enabled is true the map synchronization uses an async process that runs on a background thread.

---

void map_set_use_edge_connections(map: RID, enabled: bool) 

Set the navigation map edge connection use. If enabled is true, the navigation map allows navigation regions to use edge connections to connect with other navigation regions within proximity of the navigation map edge connection margin.

---

RID obstacle_create() 

Creates a new obstacle.

---

bool obstacle_get_avoidance_enabled(obstacle: RID) const 

Returns true if the provided obstacle has avoidance enabled.

---

int obstacle_get_avoidance_layers(obstacle: RID) const 

Returns the avoidance_layers bitmask of the specified obstacle.

---

float obstacle_get_height(obstacle: RID) const 

Returns the height of the specified obstacle.

---

RID obstacle_get_map(obstacle: RID) const 

Returns the navigation map RID the requested obstacle is currently assigned to.

---

bool obstacle_get_paused(obstacle: RID) const 

Returns true if the specified obstacle is paused.

---

Vector3 obstacle_get_position(obstacle: RID) const 

Returns the position of the specified obstacle in world space.

---

float obstacle_get_radius(obstacle: RID) const 

Returns the radius of the specified dynamic obstacle.

---

bool obstacle_get_use_3d_avoidance(obstacle: RID) const 

Returns true if the provided obstacle uses avoidance in 3D space Vector3(x,y,z) instead of horizontal 2D Vector2(x,y) / Vector3(x,0.0,z).

---

Vector3 obstacle_get_velocity(obstacle: RID) const 

Returns the velocity of the specified dynamic obstacle.

---

PackedVector3Array obstacle_get_vertices(obstacle: RID) const 

Returns the outline vertices for the specified obstacle.

---

void obstacle_set_avoidance_enabled(obstacle: RID, enabled: bool) 

If enabled is true, the provided obstacle affects avoidance using agents.

---

void obstacle_set_avoidance_layers(obstacle: RID, layers: int) 

Set the obstacles's avoidance_layers bitmask.

---

void obstacle_set_height(obstacle: RID, height: float) 

Sets the height for the obstacle. In 3D agents will ignore obstacles that are above or below them while using 2D avoidance.

---

void obstacle_set_map(obstacle: RID, map: RID) 

Assigns the obstacle to a navigation map.

---

void obstacle_set_paused(obstacle: RID, paused: bool) 

If paused is true the specified obstacle will not be processed. For example, it will no longer affect avoidance velocities.

---

void obstacle_set_position(obstacle: RID, position: Vector3) 

Updates the position in world space for the obstacle.

---

void obstacle_set_radius(obstacle: RID, radius: float) 

Sets the radius of the dynamic obstacle.

---

void obstacle_set_use_3d_avoidance(obstacle: RID, enabled: bool) 

Sets if the obstacle uses the 2D avoidance or the 3D avoidance while avoidance is enabled.

---

void obstacle_set_velocity(obstacle: RID, velocity: Vector3) 

Sets velocity of the dynamic obstacle. Allows other agents to better predict the movement of the dynamic obstacle. Only works in combination with the radius of the obstacle.

---

void obstacle_set_vertices(obstacle: RID, vertices: PackedVector3Array) 

Sets the outline vertices for the obstacle. If the vertices are winded in clockwise order agents will be pushed in by the obstacle, else they will be pushed out.

---

void parse_source_geometry_data(navigation_mesh: NavigationMesh, source_geometry_data: NavigationMeshSourceGeometryData3D, root_node: Node, callback: Callable = Callable()) 

Parses the SceneTree for source geometry according to the properties of navigation_mesh. Updates the provided source_geometry_data resource with the resulting data. The resource can then be used to bake a navigation mesh with bake_from_source_geometry_data(). After the process is finished the optional callback will be called.

Note: This function needs to run on the main thread or with a deferred call as the SceneTree is not thread-safe.

Performance: While convenient, reading data arrays from Mesh resources can affect the frame rate negatively. The data needs to be received from the GPU, stalling the RenderingServer in the process. For performance prefer the use of e.g. collision shapes or creating the data arrays entirely in code.

---

void query_path(parameters: NavigationPathQueryParameters3D, result: NavigationPathQueryResult3D, callback: Callable = Callable()) 

Queries a path in a given navigation map. Start and target position and other parameters are defined through NavigationPathQueryParameters3D. Updates the provided NavigationPathQueryResult3D result object with the path among other results requested by the query. After the process is finished the optional callback will be called.

---

void region_bake_navigation_mesh(navigation_mesh: NavigationMesh, root_node: Node) 

Deprecated: This method is deprecated due to core threading changes. To upgrade existing code, first create a NavigationMeshSourceGeometryData3D resource. Use this resource with parse_source_geometry_data() to parse the SceneTree for nodes that should contribute to the navigation mesh baking. The SceneTree parsing needs to happen on the main thread. After the parsing is finished use the resource with bake_from_source_geometry_data() to bake a navigation mesh.

Bakes the navigation_mesh with bake source geometry collected starting from the root_node.

---

RID region_create() 

Creates a new region.

---

AABB region_get_bounds(region: RID) const 

Returns the axis-aligned bounding box for the region's transformed navigation mesh.

---

Vector3 region_get_closest_point(region: RID, to_point: Vector3) const 

Returns the navigation mesh surface point closest to the provided to_point on the navigation region.

---

Vector3 region_get_closest_point_normal(region: RID, to_point: Vector3) const 

Returns the navigation mesh surface normal closest to the provided to_point on the navigation region.

---

Vector3 region_get_closest_point_to_segment(region: RID, start: Vector3, end: Vector3, use_collision: bool = false) const 

Returns the navigation mesh surface point closest to the provided start and end segment on the navigation region.

If use_collision is true, a closest point test is only done when the segment intersects with the navigation mesh surface.

---

Vector3 region_get_connection_pathway_end(region: RID, connection: int) const 

Returns the ending point of a connection door. connection is an index between 0 and the return value of region_get_connections_count().

---

Vector3 region_get_connection_pathway_start(region: RID, connection: int) const 

Returns the starting point of a connection door. connection is an index between 0 and the return value of region_get_connections_count().

---

int region_get_connections_count(region: RID) const 

Returns how many connections this region has with other regions in the map.

---

bool region_get_enabled(region: RID) const 

Returns true if the specified region is enabled.

---

float region_get_enter_cost(region: RID) const 

Returns the enter cost of this region.

---

int region_get_iteration_id(region: RID) const 

Returns the current iteration ID of the navigation region. Every time the navigation region changes and synchronizes, the iteration ID increases. An iteration ID of 0 means the navigation region has never synchronized.

Note: The iteration ID will wrap around to 1 after reaching its range limit.

---

RID region_get_map(region: RID) const 

Returns the navigation map RID the requested region is currently assigned to.

---

int region_get_navigation_layers(region: RID) const 

Returns the region's navigation layers.

---

int region_get_owner_id(region: RID) const 

Returns the ObjectID of the object which manages this region.

---

Vector3 region_get_random_point(region: RID, navigation_layers: int, uniformly: bool) const 

Returns a random position picked from all region polygons with matching navigation_layers.

If uniformly is true, all region polygons and faces are weighted by their surface area (slower).

If uniformly is false, just a random polygon and face is picked (faster).

---

Transform3D region_get_transform(region: RID) const 

Returns the global transformation of this region.

---

float region_get_travel_cost(region: RID) const 

Returns the travel cost of this region.

---

bool region_get_use_async_iterations(region: RID) const 

Returns true if the region uses an async synchronization process that runs on a background thread.

---

bool region_get_use_edge_connections(region: RID) const 

Returns true if the navigation region is set to use edge connections to connect with other navigation regions within proximity of the navigation map edge connection margin.

---

bool region_owns_point(region: RID, point: Vector3) const 

Returns true if the provided point in world space is currently owned by the provided navigation region. Owned in this context means that one of the region's navigation mesh polygon faces has a possible position at the closest distance to this point compared to all other navigation meshes from other navigation regions that are also registered on the navigation map of the provided region.

If multiple navigation meshes have positions at equal distance the navigation region whose polygons are processed first wins the ownership. Polygons are processed in the same order that navigation regions were registered on the NavigationServer.

Note: If navigation meshes from different navigation regions overlap (which should be avoided in general) the result might not be what is expected.

---

void region_set_enabled(region: RID, enabled: bool) 

If enabled is true, the specified region will contribute to its current navigation map.

---

void region_set_enter_cost(region: RID, enter_cost: float) 

Sets the enter_cost for this region.

---

void region_set_map(region: RID, map: RID) 

Sets the map for the region.

---

void region_set_navigation_layers(region: RID, navigation_layers: int) 

Set the region's navigation layers. This allows selecting regions from a path request (when using map_get_path()).

---

void region_set_navigation_mesh(region: RID, navigation_mesh: NavigationMesh) 

Sets the navigation mesh for the region.

---

void region_set_owner_id(region: RID, owner_id: int) 

Set the ObjectID of the object which manages this region.

---

void region_set_transform(region: RID, transform: Transform3D) 

Sets the global transformation for the region.

---

void region_set_travel_cost(region: RID, travel_cost: float) 

Sets the travel_cost for this region.

---

void region_set_use_async_iterations(region: RID, enabled: bool) 

If enabled is true the region uses an async synchronization process that runs on a background thread.

---

void region_set_use_edge_connections(region: RID, enabled: bool) 

If enabled is true, the navigation region will use edge connections to connect with other navigation regions within proximity of the navigation map edge connection margin.

---

void set_active(active: bool) 

Control activation of this server.

---

void set_debug_enabled(enabled: bool) 

If true enables debug mode on the NavigationServer.

---

PackedVector3Array simplify_path(path: PackedVector3Array, epsilon: float) 

Returns a simplified version of path with less critical path points removed. The simplification amount is in worlds units and controlled by epsilon. The simplification uses a variant of Ramer-Douglas-Peucker algorithm for curve point decimation.

Path simplification can be helpful to mitigate various path following issues that can arise with certain agent types and script behaviors. E.g. "steering" agents or avoidance in "open fields".

---

RID source_geometry_parser_create() 

Creates a new source geometry parser. If a Callable is set for the parser with source_geometry_parser_set_callback() the callback will be called for every single node that gets parsed whenever parse_source_geometry_data() is used.

---

void source_geometry_parser_set_callback(parser: RID, callback: Callable) 

Sets the callback Callable for the specific source geometry parser. The Callable will receive a call with the following parameters:

- navigation_mesh - The NavigationMesh reference used to define the parse settings. Do NOT edit or add directly to the navigation mesh.
- source_geometry_data - The NavigationMeshSourceGeometryData3D reference. Add custom source geometry for navigation mesh baking to this object.
- node - The Node that is parsed.
# NavigationServer3DManager

Inherits: Object

A singleton for managing NavigationServer3D implementations.

## Description

NavigationServer3DManager is the API for registering NavigationServer3D implementations and setting the default implementation.

Note: It is not possible to switch servers at runtime. This class is only used on startup at the server initialization level.

## Methods

void | register_server(name: String, create_callback: Callable)
void | set_default_server(name: String, priority: int)

---

## Method Descriptions

void register_server(name: String, create_callback: Callable) 

Registers a NavigationServer3D implementation by passing a name and a Callable that returns a NavigationServer3D object.

---

void set_default_server(name: String, priority: int) 

Sets the default NavigationServer3D implementation to the one identified by name, if priority is greater than the priority of the current default implementation.
# Node3DGizmo

Inherits: RefCounted < Object

Inherited By: EditorNode3DGizmo

Abstract class to expose editor gizmos for Node3D.

## Description

This abstract class helps connect the Node3D scene with the editor-specific EditorNode3DGizmo class.

Node3DGizmo by itself has no exposed API, refer to Node3D.add_gizmo() and pass it an EditorNode3DGizmo instance.
# OfflineMultiplayerPeer

Inherits: MultiplayerPeer < PacketPeer < RefCounted < Object

A MultiplayerPeer which is always connected and acts as a server.

## Description

This is the default MultiplayerAPI.multiplayer_peer for the Node.multiplayer. It mimics the behavior of a server with no peers connected.

This means that the SceneTree will act as the multiplayer authority by default. Calls to MultiplayerAPI.is_server() will return true, and calls to MultiplayerAPI.get_unique_id() will return MultiplayerPeer.TARGET_PEER_SERVER.
# OggPacketSequencePlayback

Inherits: RefCounted < Object

There is currently no description for this class. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!
# OpenXRAnchorTracker

Experimental: This class may be changed or removed in future versions.

Inherits: OpenXRSpatialEntityTracker < XRPositionalTracker < XRTracker < RefCounted < Object

Positional tracker for our spatial entity anchor extension.

## Description

Positional tracker for our OpenXR spatial entity anchor extension, it tracks a user defined location in real space and maps it to our virtual space.

## Properties

String | uuid | ""

## Methods

bool | has_uuid() const

---

## Signals

uuid_changed() 

Emitted when the UUID for this anchor was changed.

---

## Property Descriptions

String uuid = "" 

- void set_uuid(value: String)
- String get_uuid()

The UUID provided for persistent anchors.

---

## Method Descriptions

bool has_uuid() const 

Returns true if a non-zero UUID is set.
# OpenXRAndroidThreadSettingsExtension

Inherits: OpenXRExtensionWrapper < Object

Wraps the XR_KHR_android_thread_settings [https://registry.khronos.org/OpenXR/specs/1.1/html/xrspec.html#XR_KHR_android_thread_settings] extension.

## Description

For XR to be comfortable, it is important for applications to deliver frames quickly and consistently. In order to make sure the important application threads get their full share of time, these threads must be identified to the system, which will adjust their scheduling priority accordingly.

## Methods

bool | set_application_thread_type(thread_type: ThreadType, thread_id: int = 0)

---

## Enumerations

enum ThreadType
ThreadType THREAD_TYPE_APPLICATION_MAIN = 0

Hints to the XR runtime that the thread is doing time critical CPU tasks.

ThreadType THREAD_TYPE_APPLICATION_WORKER = 1

Hints to the XR runtime that the thread is doing background CPU tasks.

ThreadType THREAD_TYPE_RENDERER_MAIN = 2

Hints to the XR runtime that the thread is doing time critical graphics device tasks.

ThreadType THREAD_TYPE_RENDERER_WORKER = 3

Hints to the XR runtime that the thread is doing background graphics device tasks.

---

## Method Descriptions

bool set_application_thread_type(thread_type: ThreadType, thread_id: int = 0) 

Sets the thread type of the given thread, so that the XR runtime can adjust its scheduling priority accordingly.

thread_id refers to the OS thread id (ie from gettid()). When thread_id is 0, it will set the thread type of the current thread.

NOTE: The id returned by Thread.get_id() is incompatible with thread_id.
# OpenXRAPIExtension

Inherits: RefCounted < Object

Makes the OpenXR API available for GDExtension.

## Description

OpenXRAPIExtension makes OpenXR available for GDExtension. It provides the OpenXR API to GDExtension through the get_instance_proc_addr() method, and the OpenXR instance through get_instance().

It also provides methods for querying the status of OpenXR initialization, and helper methods for ease of use of the API with GDExtension.

## Tutorials

- XrResult documentation [https://registry.khronos.org/OpenXR/specs/1.0/man/html/XrResult.html]
- XrInstance documentation [https://registry.khronos.org/OpenXR/specs/1.0/man/html/XrInstance.html]
- XrSpace documentation [https://registry.khronos.org/OpenXR/specs/1.0/man/html/XrSpace.html]
- XrSession documentation [https://registry.khronos.org/OpenXR/specs/1.0/man/html/XrSession.html]
- XrSystemId documentation [https://registry.khronos.org/OpenXR/specs/1.0/man/html/XrSystemId.html]
- xrBeginSession documentation [https://registry.khronos.org/OpenXR/specs/1.0/man/html/xrBeginSession.html]
- XrPosef documentation [https://registry.khronos.org/OpenXR/specs/1.0/man/html/XrPosef.html]

## Methods

int | action_get_handle(action: RID)
void | begin_debug_label_region(label_name: String)
bool | can_render()
void | end_debug_label_region()
RID | find_action(name: String, action_set: RID)
String | get_error_string(result: int)
int | get_hand_tracker(hand_index: int)
int | get_instance()
int | get_instance_proc_addr(name: String)
int | get_next_frame_time()
int | get_openxr_version()
int | get_play_space()
int | get_predicted_display_time()
int | get_projection_layer()
float | get_render_state_z_far()
float | get_render_state_z_near()
int | get_session()
PackedInt64Array | get_supported_swapchain_formats()
String | get_swapchain_format_name(swapchain_format: int)
int | get_system_id()
int | get_view_configuration() const
int | get_view_count() const
void | insert_debug_label(label_name: String)
OpenXRAlphaBlendModeSupport | is_environment_blend_mode_alpha_supported()
bool | is_initialized()
bool | is_running()
bool | openxr_is_enabled(check_run_in_editor: bool) static
void | openxr_swapchain_acquire(swapchain: int)
int | openxr_swapchain_create(create_flags: int, usage_flags: int, swapchain_format: int, width: int, height: int, sample_count: int, array_size: int)
void | openxr_swapchain_free(swapchain: int)
RID | openxr_swapchain_get_image(swapchain: int)
int | openxr_swapchain_get_swapchain(swapchain: int)
void | openxr_swapchain_release(swapchain: int)
void | register_composition_layer_provider(extension: OpenXRExtensionWrapper)
void | register_frame_info_extension(extension: OpenXRExtensionWrapper)
void | register_projection_layer_extension(extension: OpenXRExtensionWrapper)
void | register_projection_views_extension(extension: OpenXRExtensionWrapper)
void | set_custom_play_space(space: const void*)
void | set_emulate_environment_blend_mode_alpha_blend(enabled: bool)
void | set_object_name(object_type: int, object_handle: int, object_name: String)
void | set_render_region(render_region: Rect2i)
void | set_velocity_depth_texture(render_target: RID)
void | set_velocity_target_size(target_size: Vector2i)
void | set_velocity_texture(render_target: RID)
Transform3D | transform_from_pose(pose: const void*)
void | unregister_composition_layer_provider(extension: OpenXRExtensionWrapper)
void | unregister_frame_info_extension(extension: OpenXRExtensionWrapper)
void | unregister_projection_layer_extension(extension: OpenXRExtensionWrapper)
void | unregister_projection_views_extension(extension: OpenXRExtensionWrapper)
void | update_main_swapchain_size()
bool | xr_result(result: int, format: String, args: Array)

---

## Enumerations

enum OpenXRAlphaBlendModeSupport
OpenXRAlphaBlendModeSupport OPENXR_ALPHA_BLEND_MODE_SUPPORT_NONE = 0

Means that XRInterface.XR_ENV_BLEND_MODE_ALPHA_BLEND isn't supported at all.

OpenXRAlphaBlendModeSupport OPENXR_ALPHA_BLEND_MODE_SUPPORT_REAL = 1

Means that XRInterface.XR_ENV_BLEND_MODE_ALPHA_BLEND is really supported.

OpenXRAlphaBlendModeSupport OPENXR_ALPHA_BLEND_MODE_SUPPORT_EMULATING = 2

Means that XRInterface.XR_ENV_BLEND_MODE_ALPHA_BLEND is emulated.

---

## Method Descriptions

int action_get_handle(action: RID) 

Returns the corresponding XrAction OpenXR handle for the given action RID.

---

void begin_debug_label_region(label_name: String) 

Begins a new debug label region, this label will be reported in debug messages for any calls following this until end_debug_label_region() is called. Debug labels can be stacked.

---

bool can_render() 

Returns true if OpenXR is initialized for rendering with an XR viewport.

---

void end_debug_label_region() 

Marks the end of a debug label region. Removes the latest debug label region added by calling begin_debug_label_region().

---

RID find_action(name: String, action_set: RID) 

Returns the RID corresponding to an Action of a matching name, optionally limited to a specified action set.

---

String get_error_string(result: int) 

Returns an error string for the given XrResult [https://registry.khronos.org/OpenXR/specs/1.0/man/html/XrResult.html].

---

int get_hand_tracker(hand_index: int) 

Returns the corresponding XRHandTrackerEXT handle for the given hand index value.

---

int get_instance() 

Returns the XrInstance [https://registry.khronos.org/OpenXR/specs/1.0/man/html/XrInstance.html] created during the initialization of the OpenXR API.

---

int get_instance_proc_addr(name: String) 

Returns the function pointer of the OpenXR function with the specified name, cast to an integer. If the function with the given name does not exist, the method returns 0.

Note: openxr/util.h contains utility macros for acquiring OpenXR functions, e.g. GDEXTENSION_INIT_XR_FUNC_V(xrCreateAction).

---

int get_next_frame_time() 

Returns the predicted display timing for the next frame.

---

int get_openxr_version() 

Returns the version of OpenXR that was initialized. Only valid after the OpenXR instance has been created. See XR_MAKE_VERSION [https://registry.khronos.org/OpenXR/specs/1.1/html/xrspec.html#XR_MAKE_VERSION] for how the version is calculated.

---

int get_play_space() 

Returns the play space, which is an XrSpace [https://registry.khronos.org/OpenXR/specs/1.0/man/html/XrSpace.html] cast to an integer.

---

int get_predicted_display_time() 

Returns the predicted display timing for the current frame.

---

int get_projection_layer() 

Returns a pointer to the render state's XrCompositionLayerProjection struct.

Note: This method should only be called from the rendering thread.

---

float get_render_state_z_far() 

Returns the far boundary value of the camera frustum.

Note: This is only accessible in the render thread.

---

float get_render_state_z_near() 

Returns the near boundary value of the camera frustum.

Note: This is only accessible in the render thread.

---

int get_session() 

Returns the OpenXR session, which is an XrSession [https://registry.khronos.org/OpenXR/specs/1.0/man/html/XrSession.html] cast to an integer.

---

PackedInt64Array get_supported_swapchain_formats() 

Returns an array of supported swapchain formats.

---

String get_swapchain_format_name(swapchain_format: int) 

Returns the name of the specified swapchain format.

---

int get_system_id() 

Returns the ID of the system, which is an XrSystemId [https://registry.khronos.org/OpenXR/specs/1.0/man/html/XrSystemId.html] cast to an integer.

---

int get_view_configuration() const 

Returns the view configuration type, which is an XrViewConfigurationType [https://registry.khronos.org/OpenXR/specs/1.0/man/html/XrViewConfigurationType.html] cast to an integer.

---

int get_view_count() const 

Returns the number of views. It is usually two, one for each eye, but may differ with different view configurations.

---

void insert_debug_label(label_name: String) 

Inserts a debug label, this label is reported in any debug message resulting from the OpenXR calls that follows, until any of begin_debug_label_region(), end_debug_label_region(), or insert_debug_label() is called.

---

OpenXRAlphaBlendModeSupport is_environment_blend_mode_alpha_supported() 

Returns OpenXRAlphaBlendModeSupport denoting if XRInterface.XR_ENV_BLEND_MODE_ALPHA_BLEND is really supported, emulated or not supported at all.

---

bool is_initialized() 

Returns true if OpenXR is initialized.

---

bool is_running() 

Returns true if OpenXR is running (xrBeginSession [https://registry.khronos.org/OpenXR/specs/1.0/man/html/xrBeginSession.html] was successfully called and the swapchains were created).

---

bool openxr_is_enabled(check_run_in_editor: bool) static 

Returns true if OpenXR is enabled.

---

void openxr_swapchain_acquire(swapchain: int) 

Acquires the image of the provided swapchain.

---

int openxr_swapchain_create(create_flags: int, usage_flags: int, swapchain_format: int, width: int, height: int, sample_count: int, array_size: int) 

Returns a pointer to a new swapchain created using the provided parameters.

---

void openxr_swapchain_free(swapchain: int) 

Destroys the provided swapchain and frees it from memory.

---

RID openxr_swapchain_get_image(swapchain: int) 

Returns the RID of the provided swapchain's image.

---

int openxr_swapchain_get_swapchain(swapchain: int) 

Returns the XrSwapchain handle of the provided swapchain.

---

void openxr_swapchain_release(swapchain: int) 

Releases the image of the provided swapchain.

---

void register_composition_layer_provider(extension: OpenXRExtensionWrapper) 

Registers the given extension as a composition layer provider.

Note: This cannot be called after the OpenXR session has started. However, it can be called in OpenXRExtensionWrapper._on_session_created().

---

void register_frame_info_extension(extension: OpenXRExtensionWrapper) 

Registers the given extension as modifying frame info via the OpenXRExtensionWrapper._set_frame_wait_info_and_get_next_pointer(), OpenXRExtensionWrapper._set_view_locate_info_and_get_next_pointer(), or OpenXRExtensionWrapper._set_frame_end_info_and_get_next_pointer() virtual methods.

Note: This cannot be called after the OpenXR session has started. However, it can be called in OpenXRExtensionWrapper._on_session_created().

---

void register_projection_layer_extension(extension: OpenXRExtensionWrapper) 

Registers the given extension as modifying XrCompositionLayerProjection via the OpenXRExtensionWrapper._set_projection_layer_and_get_next_pointer() virtual method.

Note: This cannot be called after the OpenXR session has started. However, it can be called in OpenXRExtensionWrapper._on_session_created().

---

void register_projection_views_extension(extension: OpenXRExtensionWrapper) 

Registers the given extension as a provider of additional data structures to projections views.

Note: This cannot be called after the OpenXR session has started. However, it can be called in OpenXRExtensionWrapper._on_session_created().

---

void set_custom_play_space(space: const void*) 

Sets the reference space used by OpenXR to the given XrSpace [https://registry.khronos.org/OpenXR/specs/1.0/man/html/XrSpace.html] (cast to a void *).

---

void set_emulate_environment_blend_mode_alpha_blend(enabled: bool) 

If set to true, an OpenXR extension is loaded which is capable of emulating the XRInterface.XR_ENV_BLEND_MODE_ALPHA_BLEND blend mode.

---

void set_object_name(object_type: int, object_handle: int, object_name: String) 

Set the object name of an OpenXR object, used for debug output. object_type must be a valid OpenXR XrObjectType enum and object_handle must be a valid OpenXR object handle.

---

void set_render_region(render_region: Rect2i) 

Sets the render region to render_region, overriding the normal render target's rect.

---

void set_velocity_depth_texture(render_target: RID) 

Sets the render target of the velocity depth texture.

---

void set_velocity_target_size(target_size: Vector2i) 

Sets the target size of the velocity and velocity depth textures.

---

void set_velocity_texture(render_target: RID) 

Sets the render target of the velocity texture.

---

Transform3D transform_from_pose(pose: const void*) 

Creates a Transform3D from an XrPosef [https://registry.khronos.org/OpenXR/specs/1.0/man/html/XrPosef.html].

---

void unregister_composition_layer_provider(extension: OpenXRExtensionWrapper) 

Unregisters the given extension as a composition layer provider.

Note: This cannot be called while the OpenXR session is still running.

---

void unregister_frame_info_extension(extension: OpenXRExtensionWrapper) 

Unregisters the given extension as modifying frame info.

Note: This cannot be called while the OpenXR session is still running.

---

void unregister_projection_layer_extension(extension: OpenXRExtensionWrapper) 

Unregisters the given extension as modifying XrCompositionLayerProjection.

Note: This cannot be called while the OpenXR session is still running.

---

void unregister_projection_views_extension(extension: OpenXRExtensionWrapper) 

Unregisters the given extension as a provider of additional data structures to projections views.

Note: This cannot be called while the OpenXR session is still running.

---

void update_main_swapchain_size() 

Request the recommended resolution from the OpenXR runtime and update the main swapchain size if it has changed.

---

bool xr_result(result: int, format: String, args: Array) 

Returns true if the provided XrResult [https://registry.khronos.org/OpenXR/specs/1.0/man/html/XrResult.html] (cast to an integer) is successful. Otherwise returns false and prints the XrResult [https://registry.khronos.org/OpenXR/specs/1.0/man/html/XrResult.html] converted to a string, with the specified additional information.
