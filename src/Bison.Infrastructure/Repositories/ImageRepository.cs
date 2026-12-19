using Bison.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Bison.Core.DTOs;
using Bison.Core.Models;
using Bison.Core.Interfaces;
using System.Net;

namespace Bison.Infrastructure.Repositories;

public class ImageRepository : IImageRepository
{
    private const string timestampFormat = "MM/dd/yy H:mm:ss";
    private readonly BisonDBContext _context;
    private const int pageSize = 32;

    public ImageRepository(BisonDBContext context)
    {
        _context = context;
    }

    // retrives a image from its Id
    public async Task<ImageDTO?> GetImage(int imageId)
    {
        var image = await _context.Images.FindAsync(imageId);
        if (image is null) return null;
        return new ImageDTO(image.ImageId, image.Data, image.ContentType);
    }
}