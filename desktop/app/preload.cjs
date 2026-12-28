'use strict'
const {contextBridge,ipcRenderer}=require('electron')
contextBridge.exposeInMainWorld('shellAPI',{
  send:(cmd,value)=>ipcRenderer.send('command',cmd,value),
  observe:callback=>ipcRenderer.on('state',(_event,state)=>callback(state))
})
