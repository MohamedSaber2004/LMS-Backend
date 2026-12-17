# Realtime Chat Events & Hub Reference

SignalR Hub endpoint: `/hubs/conversations` (`ConversationsHub`, requires authentication).

## Server → Client Events

Events emitted by `SignalRConversationNotifier`:

| Event | Target Group | Payload | Description |
| :--- | :--- | :--- | :--- |
| `MessageReceived` | `Conversation` (`conversationId`) | `ConversationMessageDto` | Sent when a new message is added to a conversation. |
| `ConversationStarted` | `User` (`counterpartUserId`) | `ConversationDto` | Sent to the counterpart user when a new conversation is started. |
| `ConversationUpdated` | `User` (each participant) | `ConversationDto` | Sent to all participants when conversation metadata updates. |
| `UnreadChanged` | `User` (`userId`) | `UnreadChangedDto` (`ConversationId`, `UnreadCount`) | Sent when a user's unread count changes for a conversation. |
| `ReadChanged` | `Conversation` (`conversationId`) | `ReadChangedDto` (`ConversationId`, `UserId`, `LastReadAt`) | Sent when a participant marks a conversation as read. |

## Client → Server Methods

Methods invokable on `ConversationsHub`:

### `GetConversations`
- **Parameters:** `int pageNumber`, `int pageSize`
- **Returns:** `ApiResponse<PagginatedResult<ConversationDto>>`

### `GetConversation`
- **Parameters:** `Guid conversationId`
- **Returns:** `ApiResponse<ConversationDto>`

### `GetMessages`
- **Parameters:** `Guid conversationId`, `int pageNumber = 1`, `int pageSize = 30`
- **Returns:** `ApiResponse<ConversationMessagePageDto>`

### `GetUnreadCount`
- **Parameters:** None
- **Returns:** `ApiResponse<UnreadCountDto>`

### `JoinConversation`
- **Parameters:** `Guid conversationId`
- **Returns:** `ApiResponse<ConversationAccessDto>`

### `SendMessage`
- **Parameters:** `Guid conversationId`, `string? body = null`, `MediaKind? mediaKind = null`, `string? attachmentUrl = null`, `string? attachmentName = null`
- **Returns:** `ApiResponse<ConversationMessageDto>`

### `MarkRead`
- **Parameters:** `Guid conversationId`
- **Returns:** `ApiResponse<ReadChangedDto>`

### `LeaveConversation`
- **Parameters:** `Guid conversationId`
- **Returns:** `ApiResponse`
