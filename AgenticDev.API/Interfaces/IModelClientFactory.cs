using System;
using Microsoft.Extensions.AI;

namespace AgenticDev.API.Interfaces;

public interface IModelClientFactory
{
    IChatClient Create(string modelName);
}
