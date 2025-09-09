#include <stdlib.h>
#include <stdio.h>

int main()
{
    int *array = (int*)malloc(sizeof(int) * 10);
    printf("%d\n", array);

    //base adddress + (i * sizeof(int));
    for(int i = 0; i < 10; i++)
    {
        printf("%d", &array[i]);
        printf("\n");
    }
}
