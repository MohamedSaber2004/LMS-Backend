# LiveKit Chat Integration Guide (Web - React)

This guide explains how to integrate real-time chat (text + media) in **React** so that Web and Mobile (Flutter) clients sync seamlessly inside the same LiveKit room.

## 1. Contract & Constants

- **Data Channel Topic:** `lk.chat`
- **Delivery Mode:** `reliable: true`
- **MediaKind Enum** (matches `LMS.Domain.Enums.MediaKind`):
  ```ts
  export enum MediaKind {
    Image = 0,
    Video = 1,
    Audio = 2,
    Document = 3,
  }
  ```

## 2. Unified Message Payload (JSON)

Both Web and Mobile must send and parse the exact same JSON structure:

```ts
export interface LiveChatMessage {
  id: string;
  message?: string;        // Text content or optional caption for media
  mediaType?: MediaKind;   // Omit or null for plain text messages
  fileName?: string;       // Returned from backend upload endpoint
  senderName: string;
  timestamp: number;       // Unix timestamp in milliseconds
}
```

## 3. React Hook Example (`useLiveKitChat.ts`)

```tsx
import { useEffect, useState, useCallback } from 'react';
import { RoomEvent } from 'livekit-client';
import { useRoomContext } from '@livekit/components-react';

const CHAT_TOPIC = 'lk.chat';

export enum MediaKind {
  Image = 0,
  Video = 1,
  Audio = 2,
  Document = 3,
}

export interface LiveChatMessage {
  id: string;
  message?: string;
  mediaType?: MediaKind;
  fileName?: string;
  senderName: string;
  timestamp: number;
}

export function useLiveKitChat(senderName: string) {
  const room = useRoomContext();
  const [messages, setMessages] = useState<LiveChatMessage[]>([]);

  // Listen for incoming messages from Web or Mobile
  useEffect(() => {
    const handleData = (
      payload: Uint8Array,
      _participant: unknown,
      _kind: unknown,
      topic?: string
    ) => {
      if (topic !== CHAT_TOPIC) return;
      try {
        const decoded = new TextDecoder().decode(payload);
        const msg: LiveChatMessage = JSON.parse(decoded);
        setMessages((prev) => [...prev, msg]);
      } catch (err) {
        console.error('Failed to parse chat message:', err);
      }
    };

    room.on(RoomEvent.DataReceived, handleData);
    return () => {
      room.off(RoomEvent.DataReceived, handleData);
    };
  }, [room]);

  // Send text or media message
  const sendMessage = useCallback(
    async (params: { message?: string; mediaType?: MediaKind; fileName?: string }) => {
      const msg: LiveChatMessage = {
        id: Date.now().toString(),
        message: params.message,
        mediaType: params.mediaType,
        fileName: params.fileName,
        senderName,
        timestamp: Date.now(),
      };

      const data = new TextEncoder().encode(JSON.stringify(msg));
      await room.localParticipant.publishData(data, {
        reliable: true,
        topic: CHAT_TOPIC,
      });

      // Add locally because publishData does not echo back to the sender
      setMessages((prev) => [...prev, msg]);
    },
    [room, senderName]
  );

  return { messages, sendMessage };
}
```

## 4. Media Upload Flow
1. Upload the file to the backend upload endpoint.
2. Receive `fileName` from the response.
3. Call `sendMessage({ mediaType: MediaKind.Image, fileName, message: 'optional caption' })`.
4. When rendering a received message with `fileName`, prepend your storage base URL to display the media based on `mediaType`.
