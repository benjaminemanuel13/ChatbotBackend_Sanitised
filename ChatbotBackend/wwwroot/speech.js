

var authorizationEndpoint = "http://localhost:5083/token"; // Update this to your own endpoint that returns a valid token for the Speech Service

var subscriptionKey, regionOptions;
var authorizationToken;
var voiceOptions, isSsml;
var synthesizer;
var region;
var speechConfig;
var recognizer;

var initDone = false;

function startSpeechGo() {
    RequestToken();
}

function setUrl(url) {
    authorizationEndpoint = url;
}

var queue = [];
var isSpeechPlaying = false;

function speakWords(words) {
    if (!words) {
        return;
    }

    if (isSpeechPlaying) {
        queue.push(words);
        return;
    }

    isSpeechPlaying = true;

    try {
        synthesizer.speakTextAsync(words,
            result => {
                if (result) {
                    //synthesizer.close();
                    console.log("reason:", result.reason);
                    console.log("audio length:", result.audioData && result.audioData.byteLength);
                    
                    const blob = new Blob([result.audioData], { type: "audio/wav" });
                    const url = URL.createObjectURL(blob);

                    const audio = new Audio(url);
                    
                    audio.addEventListener("ended", () => {
                        URL.revokeObjectURL(url);
                        isSpeechPlaying = false;

                        if (queue.length > 0) {
                            const nextWords = queue.shift();
                            speakWords(nextWords);
                        }
                    });

                    audio.play().catch(e => {
                        console.error("audio play error", e);
                        URL.revokeObjectURL(url);
                        isSpeechPlaying = false;

                        if (queue.length > 0) {
                            const nextWords = queue.shift();
                            speakWords(nextWords);
                        }
                    });
                    
                    return result.audioData;
                }

                isSpeechPlaying = false;
                if (queue.length > 0) {
                    const nextWords = queue.shift();
                    speakWords(nextWords);
                }
            },
            error => {
                console.log(error);
                isSpeechPlaying = false;
                if (queue.length > 0) {
                    const nextWords = queue.shift();
                    speakWords(nextWords);
                }
            });
    }
    catch (ex) {
        isSpeechPlaying = false;
        alert(ex.message);
    }
}

function RequestToken() {
    if (authorizationEndpoint) {
        var a = new XMLHttpRequest();
        a.open("GET", authorizationEndpoint);
        a.setRequestHeader("Content-Type", "application/x-www-form-urlencoded");
        a.send("");
        a.onload = function () {
            //console.log(this.responseText);
            var token = JSON.parse(atob(this.responseText.split(".")[1]));
            region = token.region;
            authorizationToken = this.responseText;

            console.log("Got an authorization token: " + token);

            initSpeech();
        }
    }
};

function initSpeech() {
    speechConfig = SpeechSDK.SpeechConfig.fromAuthorizationToken(authorizationToken, region);
    speechConfig.speechSynthesisLanguage = "en-US";
    
    speechConfig.speechSynthesisVoiceName = "en-GB-LibbyNeural";

    const stream = SpeechSDK.AudioOutputStream.createPullStream();
    const audioConfig = SpeechSDK.AudioConfig.fromStreamOutput(stream);

    synthesizer = new SpeechSDK.SpeechSynthesizer(speechConfig, audioConfig);

    synthesizer.synthesisCompleted = function (s, e) {
        console.log(e);
    };

    synthesizer.SynthesisCanceled = function (s, e) {
        const cancellationDetails = SpeechSDK.CancellationDetails.fromResult(e.result);
        let str = "(cancel) Reason: " + SpeechSDK.CancellationReason[cancellationDetails.reason];
        if (cancellationDetails.reason === SpeechSDK.CancellationReason.Error) {
            str += ": " + e.result.errorDetails;
        }
        window.console.log(e);
        window.console.log(str);
    };
};

function startRecognizer() {
    recognizer = new SpeechSDK.SpeechRecognizer(speechConfig);

    recognizer.recognized = async function (s, e) {
        if (e.result.reason === SpeechSDK.ResultReason.RecognizedSpeech) {
            console.log(`Recognized: ${e.result.text}`);
            //await callAsk(e.result.text, tassistantId, tthreadId);
            speakWords(e.result.text);
        }
        else if (e.result.reason === SpeechSDK.ResultReason.NoMatch) {
            console.log("No speech recognized");
        }
    };

    recognizer.canceled = function (s, e) { console.error(`Recognition canceled: ${e.reason}`); };

    recognizer.startContinuousRecognitionAsync(
        function () {
            console.log("Continuous Recognition Started");
        },
        function (err) {
            console.error("Error starting continuous recognition: " + err);
        }
    );
}

function stopRecognizer() {
    recognizer.stopContinuousRecognitionAsync()
    recognizer.close()
}