// SPDX-FileCopyrightText: 2016-2018, 2026 Christophe LEFEBVRE <https://github.com/ChrL73>
// SPDX-License-Identifier: AGPL-3.0-only

#include "MapServer.h"

#include <cstring>
#include <string>

int main(int argc, char* argv[])
{
    bool softExit = false;
    if (argc >= 2 && strcmp(argv[1], "softExit") == 0)
    {
        softExit = true;
    }

    int cleanThreadSleepMs = 5;
    int checkTimeoutSleepMs = 200;
    time_t timeoutInSeconds = 300;

    map_server::MapServer mapServer(timeoutInSeconds, cleanThreadSleepMs, checkTimeoutSleepMs, softExit);

    int result = mapServer.run();

    return result;
}
