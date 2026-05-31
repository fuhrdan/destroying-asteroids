//*****************************************************************************
//** 2126. Destroying Asteroids                                     leetcode **
//*****************************************************************************

int compare(const void* a, const void* b)
{
    return (*(int*)a - *(int*)b);
}

bool asteroidsDestroyed(int mass, int* asteroids, int asteroidsSize)
{
    long long m = mass;

    qsort(asteroids, asteroidsSize, sizeof(int), compare);

    for (int x = 0; x < asteroidsSize; x++)
    {
        if (m < asteroids[x])
        {
            return false;
        }

        m += asteroids[x];
    }

    return true;
}