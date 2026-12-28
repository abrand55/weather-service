FROM registry.access.redhat.com/ubi9/dotnet-100:9.9-1795117205
ARG APP_NAME_ARG
ENV APP_NAME=$APP_NAME_ARG
USER root
WORKDIR /app
COPY / /app/
RUN chmod 755 /app/ ; chown 1001:1001 /app/
USER 1001
ENTRYPOINT dotnet $APP_NAME.dll
