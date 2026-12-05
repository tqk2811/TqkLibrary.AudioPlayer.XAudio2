#include "pch.h"
#include "XAudio2VoiceCallback.h"


XAudio2VoiceCallback::XAudio2VoiceCallback() {
}

XAudio2VoiceCallback::~XAudio2VoiceCallback() {
}

void XAudio2VoiceCallback::OnVoiceProcessingPassStart(UINT32 BytesRequired) {

}
void XAudio2VoiceCallback::OnVoiceProcessingPassEnd() {

}
void XAudio2VoiceCallback::OnStreamEnd() {
	//SetEvent(this->_waitHandle);
}
void XAudio2VoiceCallback::OnBufferStart(void* pBufferContext) {

}
void XAudio2VoiceCallback::OnBufferEnd(void* pBufferContext) {
	if (pBufferContext)
		free(pBufferContext);
}
void XAudio2VoiceCallback::OnLoopEnd(void* pBufferContext) {

}
void XAudio2VoiceCallback::OnVoiceError(void* pBufferContext, HRESULT Error) {
	// Do not free pBufferContext here: the buffer still ends with OnBufferEnd,
	// which is the single owner of the malloc'd context (avoids double free).
}