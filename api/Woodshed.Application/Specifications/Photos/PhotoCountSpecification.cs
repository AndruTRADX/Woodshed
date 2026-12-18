using Woodshed.Domain;

namespace Woodshed.Application.Specifications.Photos;

public class PhotoCountSpecification(PhotoSpecificationParams specParams)
    : BaseSpecification<Photo>(PhotoSpecification.BuildCriteria(specParams))
{ }
