"""Generate isolated synthetic English samples for the Windows speech acceptance suite."""
import argparse
import wave
from array import array
from pathlib import Path

from piper_tts import PiperVoice, SynthesisConfig

parser = argparse.ArgumentParser()
parser.add_argument("model", type=Path, help="Piper en_US-ljspeech-medium.onnx with its JSON configuration")
parser.add_argument("--output", type=Path, default=Path("Logs/speech-fixtures"))
args = parser.parse_args()
folder = args.output
folder.mkdir(exist_ok=True, parents=True)
voice = PiperVoice.load(args.model)
cases = {
    "reading-match": "We will meet at the cafe at six thirty.",
    "reading-different-time": "We will meet at the cafe at seven thirty.",
    "speaking-clear": "Let's meet at the cafe at three.",
    "speaking-grammar": "She are here. I likes to draw.",
    "speaking-off-topic": "My brother plays basketball after school.",
    "guardian-reply": "I will help you carry the shield to the blue tent.",
    "solo-a1": "I can bring a lamp and put it next to the door.",
    "solo-a2": "I will bring two shields and arrive at two fifteen.",
    "solo-b1": "The train leaves at nine, but we must arrive at eight.",
    "solo-b2": "Bring a torch and ask the guard to escort you if you have no pass.",
    "solo-c1": "Shorter drills may reduce fatigue. Compare teams with different coaches but identical training schedules.",
    "solo-c2": "The seal is conclusive evidence.",
    "solo-negative": "I will not help you carry the shield to the blue tent.",
}
for name, text in cases.items():
    entry = folder / f"{name}-source.wav"
    with wave.open(str(entry), "wb") as original:
        voice.synthesize_wav(text, original, syn_config=SynthesisConfig(length_scale=1.08))
    with wave.open(str(entry), "rb") as original:
        samples = array("h", original.readframes(original.getnframes()))
        rate = original.getframerate()
    result = array("h")
    for i in range(len(samples) * 16000 // rate):
        begin = i * rate // 16000
        end = max(begin + 1, (i + 1) * rate // 16000)
        result.append(round(sum(samples[begin:end]) / (end - begin)))
    with wave.open(str(folder / f"{name}.wav"), "wb") as output:
        output.setnchannels(1)
        output.setsampwidth(2)
        output.setframerate(16000)
        output.writeframes(result.tobytes())
