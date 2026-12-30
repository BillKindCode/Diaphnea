// SPDX-FileCopyrightText: 2016-2018, 2026 Christophe LEFEBVRE <https://github.com/ChrL73>
// SPDX-License-Identifier: AGPL-3.0-only

#include "TextInfo.h"
#include "TextInfoLine.h"

#include "ft2build.h"
#include FT_FREETYPE_H

#include <utf8cpp/utf8.h>
#include <iterator>

namespace map_server
{
    TextInfo::TextInfo(const std::vector<TextInfoLine*>& lineVector, FT_Face face, double fontSize) :
        _lineVector(lineVector),
        _width(0.0),
        _height(0.0),
        _ok(false),
        _x(0.0),
        _y(0.0)
    {
        const double minFontSize = 5.0;
        const double maxFontSize = 100.0;
        if (_lineVector.empty() || fontSize < minFontSize || fontSize > maxFontSize)
        {
            return;
        }

        int error = FT_Set_Pixel_Sizes(face, 0, static_cast<FT_UInt>(fontSize));
        if (error)
        {
            return;
        }

        double firstYMaxMax = 0.0, lastYMinMin = 0.0;
        std::size_t k, lineCount = _lineVector.size();
        for (k = 0; k < lineCount; ++k)
        {
            TextInfoLine* line = _lineVector[k];

            const std::string& text = line->getText();
            std::u32string text32;
            utf8::utf8to32(text.begin(), text.end(), std::back_inserter(text32));

            std::size_t i, n = text32.size();
            int width = 0, yMaxMax = 0, yMinMin = 0, xOffset = 0;

            for (i = 0; i < n; ++i)
            {
                FT_UInt glyph_index;
                glyph_index = FT_Get_Char_Index(face, text32[i]);

                error = FT_Load_Glyph(face, glyph_index, FT_LOAD_DEFAULT);
                if (error)
                {
                    return;
                }

                error = FT_Render_Glyph(face->glyph, FT_RENDER_MODE_MONO);
                if (error)
                {
                    return;
                }

                if (i == 0)
                {
                    xOffset = face->glyph->metrics.horiBearingX;

                    if (n == 1)
                    {
                        width += face->glyph->metrics.width;
                    }
                    else
                    {
                        width += face->glyph->advance.x - face->glyph->metrics.horiBearingX;
                    }
                }
                else if (i == n - 1)
                {
                    width += face->glyph->metrics.width + face->glyph->metrics.horiBearingX;
                }
                else
                {
                    width += face->glyph->advance.x;
                }

                if (face->glyph->metrics.horiBearingY > yMaxMax)
                {
                    yMaxMax = face->glyph->metrics.horiBearingY;
                }

                int yMin = face->glyph->metrics.horiBearingY - face->glyph->metrics.height;
                if (yMin < yMinMin)
                {
                    yMinMin = yMin;
                }
            }

            double w = static_cast<double>(width) / 64.0;
            line->setWidth(w);
            if (w > _width)
            {
                _width = w;
            }

            line->setXOffset(static_cast<double>(xOffset) / 64.0);
            line->setYOffset(static_cast<double>(yMinMin) / 64.0);

            if (k == 0)
            {
                firstYMaxMax = yMaxMax;
            }
            if (k == lineCount - 1)
            {
                lastYMinMin = yMinMin;
            }
        }

        int lineDistance = face->size->metrics.height;
        _height = static_cast<double>(firstYMaxMax - lastYMinMin + (lineCount - 1) * lineDistance) / 64.0;

        for (k = 0; k < lineCount; ++k)
        {
            TextInfoLine* line = _lineVector[k];
            line->setXOffset(line->getXOffset() - 0.5 * (_width - line->getWidth()));
            line->setYOffset(_lineVector[lineCount - 1]->getYOffset() - static_cast<double>((lineCount - 1 - k) * lineDistance) / 64.0);
        }

        _ok = true;
    }

    TextInfo::~TextInfo()
    {
        std::size_t i, n = _lineVector.size();
        for (i = 0; i < n; ++i)
        {
            delete _lineVector[i];
        }
    }
}
