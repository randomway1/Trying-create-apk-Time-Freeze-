using System;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class PixelizePass : ScriptableRenderPass
{
	private PixelizeFeature.CustomPassSettings settings;

	private RenderTargetIdentifier colorBuffer;

	private RenderTargetIdentifier pixelBuffer;

	private int pixelBufferID = Shader.PropertyToID("_PixelBuffer");

	private Material material;

	private int pixelScreenHeight;

	private int pixelScreenWidth;

	public PixelizePass(PixelizeFeature.CustomPassSettings settings)
	{
		this.settings = settings;
		base.renderPassEvent = settings.renderPassEvent;
		if (material == null)
		{
			material = CoreUtils.CreateEngineMaterial("Hidden/Pixelize");
		}
	}

	public override void OnCameraSetup(CommandBuffer cmd, ref RenderingData renderingData)
	{
		colorBuffer = renderingData.cameraData.renderer.cameraColorTarget;
		RenderTextureDescriptor cameraTargetDescriptor = renderingData.cameraData.cameraTargetDescriptor;
		pixelScreenHeight = settings.screenHeight;
		pixelScreenWidth = (int)((float)pixelScreenHeight * renderingData.cameraData.camera.aspect + 0.5f);
		material.SetVector("_BlockCount", new Vector2(pixelScreenWidth, pixelScreenHeight));
		material.SetVector("_BlockSize", new Vector2(1f / (float)pixelScreenWidth, 1f / (float)pixelScreenHeight));
		material.SetVector("_HalfBlockSize", new Vector2(0.5f / (float)pixelScreenWidth, 0.5f / (float)pixelScreenHeight));
		cameraTargetDescriptor.height = pixelScreenHeight;
		cameraTargetDescriptor.width = pixelScreenWidth;
		cmd.GetTemporaryRT(pixelBufferID, cameraTargetDescriptor, FilterMode.Point);
		pixelBuffer = new RenderTargetIdentifier(pixelBufferID);
	}

	public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
	{
		CommandBuffer commandBuffer = CommandBufferPool.Get();
		using (new ProfilingScope(commandBuffer, new ProfilingSampler("Pixelize Pass")))
		{
			Blit(commandBuffer, colorBuffer, pixelBuffer, material);
			Blit(commandBuffer, pixelBuffer, colorBuffer);
		}
		context.ExecuteCommandBuffer(commandBuffer);
		CommandBufferPool.Release(commandBuffer);
	}

	public override void OnCameraCleanup(CommandBuffer cmd)
	{
		if (cmd == null)
		{
			throw new ArgumentNullException("cmd");
		}
		cmd.ReleaseTemporaryRT(pixelBufferID);
	}
}
