"""Converts a TRX test report to Markdown, with the output of each test in a collapsible section.

Usage: python3 test-summary.py <report.trx> >> "$GITHUB_STEP_SUMMARY"
"""
import sys
import xml.etree.ElementTree as ET
from html import escape

NS = {"t": "http://microsoft.com/schemas/VisualStudio/TeamTest/2010"}
ICONS = {"Passed": "✅", "Failed": "❌"}
MAX_OUTPUT = 20_000  # GitHub rejects summaries larger than 1 MiB

results = ET.parse(sys.argv[1]).getroot().findall("t:Results/t:UnitTestResult", NS)
results.sort(key=lambda r: (r.get("outcome") != "Failed", r.get("testName")))


def count(outcome):
    return sum(r.get("outcome") == outcome for r in results)


passed, failed = count("Passed"), count("Failed")
print("## Test results\n")
print(f"{len(results)} tests: {passed} passed, {failed} failed, {len(results) - passed - failed} skipped\n")

for result in results:
    outcome = result.get("outcome")
    # everything below Output: messages and standard output, and the message and stack trace of a failure
    output = result.find("t:Output", NS)
    lines = [e.text or "" for e in output.iter() if len(e) == 0] if output is not None else []
    text = "\n".join(lines).strip()
    if len(text) > MAX_OUTPUT:
        text = text[:MAX_OUTPUT] + "\n... (truncated)"

    title = f"{ICONS.get(outcome, '⏭️')} {escape(result.get('testName'))}"
    print(f"<details{' open' if outcome == 'Failed' else ''}><summary>{title}</summary>\n")
    print(f"<pre>{escape(text) or 'No output'}</pre>\n")
    print("</details>\n")
