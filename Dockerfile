FROM mcr.microsoft.com/dotnet/runtime:8.0

LABEL maintainer="GJoge"
LABEL description="OFD to PDF converter for Linux"

# Install required dependencies
RUN apt-get update && apt-get install -y \
    libgdiplus \
    fontconfig \
    && rm -rf /var/lib/apt/lists/*

# Copy the pre-built binary
COPY ofd2pdf /usr/local/bin/
RUN chmod +x /usr/local/bin/ofd2pdf

# Set working directory for mounted volumes
WORKDIR /work

# Set the entrypoint
ENTRYPOINT ["ofd2pdf"]
