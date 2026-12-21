#!/bin/sh
# Builds the hand-in PDF: the report body from report.md, then the flowchart
# (images/bdsa-flowchart.pdf) at its own page size as the last page.
# Needs pandoc, a LaTeX installation (pdflatex) and qpdf.
set -e
cd "$(dirname "$0")"

OUT=2026_itubdsa_group_14_report.pdf
BODY=$(mktemp -t report-body).pdf
HEADER=$(mktemp -t report-header)

# Keep every figure next to the text that refers to it, and set inline code slightly smaller
# so that long commands fit on the page.
printf '%s\n' '\usepackage{float}' '\floatplacement{figure}{H}' '\renewcommand{\texttt}[1]{{\small\ttfamily #1}}' > "$HEADER"

# The last section only holds the flowchart; the PDF page is appended below instead.
sed '/^# Flowchart: From issue to merge/,$d' report.md |
  pandoc -f markdown -o "$BODY" \
    -V papersize=a4 -V geometry:margin=2.5cm -V fontsize=11pt \
    -V colorlinks=true -V linkcolor=blue -V urlcolor=blue \
    -M title-meta="Bison Project Report" \
    -H "$HEADER"

qpdf "$BODY" --pages . 1-z images/bdsa-flowchart.pdf 1 -- "$OUT"
rm -f "$BODY" "$HEADER"
echo "Wrote docs/$OUT"
