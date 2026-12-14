# LiveKit Chat Integration Guide (Mobile - Flutter)

This guide explains how to integrate real-time chat (text + media) in **Flutter** (`livekit_client`) so that Mobile and Web (React) clients sync seamlessly inside the same LiveKit room.

## 1. Contract & Constants

- **Data Channel Topic:** `lk.chat`
- **Delivery Mode:** `reliable: true`
- **MediaKind Enum** (matches `LMS.Domain.Enums.MediaKind`):
  ```dart
  enum MediaKind {
    image(0),
    video(1),
    audio(2),
    document(3);

    final int value;
    const MediaKind(this.value);

    static MediaKind? fromValue(int? value) {
      if (value == null) return null;
      return MediaKind.values.firstWhere(
        (e) => e.value == value,
        orElse: () => MediaKind.document,
      );
    }
  }
  ```

## 2. Unified Message Model (`LiveChatMessage`)

```dart
class LiveChatMessage {
  final String id;
  final String? message;
  final MediaKind? mediaType;
  final String? fileName;
  final String senderName;
  final int timestamp;

  LiveChatMessage({
    required this.id,
    this.message,
    this.mediaType,
    this.fileName,
    required this.senderName,
    required this.timestamp,
  });

  factory LiveChatMessage.fromJson(Map<String, dynamic> json) {
    return LiveChatMessage(
      id: json['id'] as String,
      message: json['message'] as String?,
      mediaType: MediaKind.fromValue(json['mediaType'] as int?),
      fileName: json['fileName'] as String?,
      senderName: json['senderName'] as String,
      timestamp: json['timestamp'] as int,
    );
  }

  Map<String, dynamic> toJson() {
    return {
      'id': id,
      if (message != null) 'message': message,
      if (mediaType != null) 'mediaType': mediaType!.value,
      if (fileName != null) 'fileName': fileName,
      'senderName': senderName,
      'timestamp': timestamp,
    };
  }
}
```

## 3. Listening & Sending in Flutter

```dart
import 'dart:convert';
import 'package:livekit_client/livekit_client.dart';

const String chatTopic = 'lk.chat';

// 1. Listen for incoming messages from Web or Mobile
EventsListener<RoomEvent> setupChatListener(
  Room room,
  void Function(LiveChatMessage msg) onMessageReceived,
) {
  final listener = room.createListener();
  listener.on<DataReceivedEvent>((event) {
    if (event.topic != chatTopic) return;
    final decoded = utf8.decode(event.data);
    final jsonMap = jsonDecode(decoded) as Map<String, dynamic>;
    onMessageReceived(LiveChatMessage.fromJson(jsonMap));
  });
  return listener;
}

// 2. Send text or media message
Future<void> sendChatMessage({
  required Room room,
  required String senderName,
  String? message,
  MediaKind? mediaType,
  String? fileName,
  required void Function(LiveChatMessage msg) onLocalAdd,
}) async {
  final msg = LiveChatMessage(
    id: DateTime.now().millisecondsSinceEpoch.toString(),
    message: message,
    mediaType: mediaType,
    fileName: fileName,
    senderName: senderName,
    timestamp: DateTime.now().millisecondsSinceEpoch,
  );

  final data = utf8.encode(jsonEncode(msg.toJson()));
  await room.localParticipant?.publishData(
    data,
    reliable: true,
    topic: chatTopic,
  );

  // Add locally because publishData does not echo back to the sender
  onLocalAdd(msg);
}
```

## 4. Media Upload Flow
1. Upload the file to the backend upload endpoint.
2. Receive `fileName` from the response.
3. Call `sendChatMessage(room: room, senderName: name, mediaType: MediaKind.image, fileName: fileName, onLocalAdd: ...)`.
4. When rendering a received message with `fileName`, prepend your storage base URL to display the media based on `mediaType`.
