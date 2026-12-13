import { HubConnectionBuilder, LogLevel } from '@microsoft/signalr'
import type { HubConnection } from '@microsoft/signalr'
import { refreshSession, tokenStore } from '../api/client'

export interface MessageAddedPayload {
  applicationId: string
  messageId: string
}

export function createChatConnection(): HubConnection {
  return new HubConnectionBuilder()
    .withUrl('/hubs/chat', {
      accessTokenFactory: async () => tokenStore.get() ?? (await refreshSession()) ?? '',
    })
    .withAutomaticReconnect([0, 2000, 5000, 10000, 20000])
    .configureLogging(LogLevel.Warning)
    .build()
}