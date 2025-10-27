using Godot;
using System;
using System.Collections.Generic;
using System.Linq;

public partial class Level1 : Node2D
{
	[Export] private Gradient _daytimeGradient;
	[Export] private Curve _musicCurve;

	private readonly PackedScene _blobScene = GD.Load<PackedScene>("res://Scenes/Characters/Blob.tscn");
	private readonly PackedScene _plantScene = GD.Load<PackedScene>("res://Scenes/Levels/Plant.tscn");
	private readonly PackedScene _itemScene = GD.Load<PackedScene>("res://Scenes/Levels/Items.tscn");
	private readonly PackedScene _doorCheckerScene = GD.Load<PackedScene>("res://Scenes/Levels/DoorChecker.tscn");

	private Timer _dayTimer;
	private Timer _blobSpawnTimer;
	private CanvasModulate _canvasModulate;
	private ColorRect _dayTransition;
	private Player _player;
	private Node2D _ySortLayer;
	private Node2D _blobSpawnPositions;
	private TileMapLayer _waterLayer;
	private TileMapLayer _soilLayer;
	private TileMapLayer _grassLayer;
	private TileMapLayer _waterSoilLayer;
	private TileMapLayer _wallsLayer;
	private TileMapLayer _houseFloorLayer;
	private BuildOverlay _buildOverlay;
	private Node2D _rain;
	private Timer _rainTimer;
	private ResourceUi _resourceUi;

	private bool _raining = false;

	public override void _Ready()
	{
		_dayTimer = GetNode<Timer>("%DayTimer");
		_blobSpawnTimer = GetNode<Timer>("%BlobSpawnTimer");
		_rainTimer = GetNode<Timer>("%RainTimer");
		_canvasModulate = GetNode<CanvasModulate>("CanvasModulate");
		_dayTransition = GetNode<ColorRect>("%DayTransition");
		_player = GetNode<Player>("YSortLayer/Player");
		_ySortLayer = GetNode<Node2D>("YSortLayer");
		_blobSpawnPositions = GetNode<Node2D>("BlobSpawnPositions");
		_waterLayer = GetNode<TileMapLayer>("%WaterLayer");
		_soilLayer = GetNode<TileMapLayer>("%SoilLayer");
		_grassLayer = GetNode<TileMapLayer>("%GrassLayer");
		_waterSoilLayer = GetNode<TileMapLayer>("%WaterSoilLayer");
		_wallsLayer = GetNode<TileMapLayer>("%WallsLayer");
		_houseFloorLayer = GetNode<TileMapLayer>("%HouseFloorLayer");
		_rain = GetNode<Node2D>("Rains");
		_buildOverlay = GetNode<BuildOverlay>("BuildOverlay");
		_resourceUi = GetNode<ResourceUi>("%ResourceUI");

		_player.OnToolInteract += OnPlayerInteract;
		_player.OnSeedInteract += OnPlayerSeedInteract;
		_player.OnBuildMode += OnPlayerBuildMode;
		_blobSpawnTimer.Timeout += OnBlobSpawnTimeout;
		_buildOverlay.OnBuild += OnBuildOverlayBuild;
		_buildOverlay.OnDelete += OnBuildOverlayDelete;
		AudioManager.Instance.PlayMusic(AudioManager.Music.LEVEL1, 0);
		_soilLayer.SetCellsTerrainConnect([new Vector2I(0, 0)], 0, 0);
		_rain.Visible = false;
		_rainTimer.Timeout += OnRainTimerTimeout;
	}




	private void OnRainTimerTimeout()
	{
		if (_raining)
		{
			_rainTimer.Start();
			_rain.Position = _player.Position;
		}
	}

	public override void _Process(double delta)
	{
		float dayTimePoint = (float)(1.0f - (_dayTimer.TimeLeft / _dayTimer.WaitTime));
		_canvasModulate.Color = _daytimeGradient.Sample(dayTimePoint);
		AudioManager.Instance.SetMusicVolume(_musicCurve.Sample(dayTimePoint));
		if (InputManager.IsActionJustPressed(UtilManager.ControlScheme.P1, InputManager.InputType.UI_FOCUS_NEXT))
		{
			DayRestart();
		}


	}

	private void DayRestart()
	{
		//GD.Print("day restart | Level1");
		var tween = GetTree().CreateTween();
		tween.TweenProperty(_dayTransition.Material, "shader_parameter/progress", 1.0, 1.0);
		tween.TweenInterval(0.5f);
		tween.TweenCallback(Callable.From(ResetLevel));
		tween.TweenProperty(_dayTransition.Material, "shader_parameter/progress", 0.0, 1.0);
	}

	private void ResetLevel()
	{
		_dayTimer.Start();
		AudioManager.Instance.StopMusic();
		AudioManager.Instance.PlayMusic(AudioManager.Music.LEVEL1);
		AudioManager.Instance.StopSpecialSFX();
		foreach (Plant plant in GetTree().GetNodesInGroup(nameof(Plant)))
		{
			plant.Grow(_waterSoilLayer.GetUsedCells().Contains(plant.SoilGridCell));
		}


		_waterSoilLayer.Clear();
		_rainTimer.Stop();
		_raining = GD.RandRange(0, 1) == 1 ? true : false;
		GD.Print("raining:" + _raining + "| Level1");
		if (_raining)
		{
			_rainTimer.Start();
			_rain.Position = _player.Position;
			AudioManager.Instance.PlaySpecialSFX(AudioManager.Sound.RAIN);
			_rain.Visible = true;
			foreach (var cell in _soilLayer.GetUsedCells())
			{
				_waterSoilLayer.SetCell(cell, 0, new Vector2I(GD.RandRange(0, 2), 0));
			}
		}
		else
		{
			_rain.Visible = false;
		}
		foreach (Tree tree in GetTree().GetNodesInGroup(nameof(Tree)))
		{
			tree.Reset();
		}
	}

	private void OnPlayerInteract(UtilManager.Tools tool, Vector2 position)
	{
		var grid_coord = new Vector2I((int)position.X / 64, (int)position.Y / 64);
		switch (tool)
		{
			case UtilManager.Tools.AXE:
				foreach (Tree tree in GetTree().GetNodesInGroup(nameof(Tree)))
				{
					if (tree.Position.DistanceTo(position) < 52)
					{
						if (tree.Health > 0)
						{
							tree.Flash();
							tree.GetApple();
							tree.Health -= 1;
						}

					}
				}
				break;
			case UtilManager.Tools.SWORD:
				foreach (Blob blob in GetTree().GetNodesInGroup(nameof(Blob)))
				{
					if (blob.Position.DistanceTo(position) < 52)
					{
						blob.Flash();
						blob.Push();
						blob.Health -= 1;
					}
				}
				break;
			case UtilManager.Tools.FISH:
				if (_waterLayer.GetCellTileData(grid_coord) == null)
				{
					GetTree().CreateTimer(0.5f).Timeout += () =>
					{
						_player.StopFishing();
					};
				}
				break;
			case UtilManager.Tools.HOE:
				TileData cell = _grassLayer.GetCellTileData(grid_coord);
				if (cell != null && cell.GetCustomData("farmable").AsBool())
				{
					_soilLayer.SetCellsTerrainConnect([grid_coord], 0, 0);
				}
				if (_raining)
				{
					_waterSoilLayer.SetCell(grid_coord, 0, new Vector2I(GD.RandRange(0, 2), 0));
				}
				break;
			case UtilManager.Tools.WATER:
				var cell1 = _soilLayer.GetCellTileData(grid_coord);
				if (cell1 != null)
				{
					_waterSoilLayer.SetCell(grid_coord, 0, new Vector2I(GD.RandRange(0, 2), 0));
				}
				break;
		}


	}

	private void OnBlobSpawnTimeout()
	{
		Blob blob = (Blob)_blobScene.Instantiate();
		_ySortLayer.AddChild(blob);
		Node2D spawnNode = (Node2D)_blobSpawnPositions.GetChildren().PickRandom();
		blob.Position = spawnNode.Position;
	}

	private void OnPlayerSeedInteract(UtilManager.Seeds seed, Vector2 position)
	{
		var grid_coord = new Vector2I((int)position.X / 64, (int)position.Y / 64);
		var soilCell = _soilLayer.GetCellTileData(grid_coord);
		List<Vector2I> existingPlantCells = new();
		foreach (Plant plant in GetTree().GetNodesInGroup(nameof(Plant)))
		{
			existingPlantCells.Add(plant.SoilGridCell);
		}
		if (soilCell != null && !existingPlantCells.Contains(grid_coord))
		{
			var plantPos = new Vector2(grid_coord.X * UtilManager.TILE_SIZE + UtilManager.TILE_SIZE / 2, grid_coord.Y * UtilManager.TILE_SIZE);
			Plant plant = (Plant)_plantScene.Instantiate();
			_ySortLayer.AddChild(plant);
			plant.Position = plantPos;
			plant.Setup(seed, grid_coord);
		}
	}

	private void OnPlayerBuildMode()
	{
		_dayTimer.Paused = true;
		_buildOverlay.Reveal(_player.Position);
		_resourceUi.StopTimer();
		_resourceUi.TweenAnimation(1.0f);
	}

	private void OnBuildOverlayBuild(Vector2I pos, UtilManager.Objects objects)
	{
		if (objects == UtilManager.Objects.WALLS)
		{
			_wallsLayer.SetCellsTerrainConnect([pos], 0, 0);
			_houseFloorLayer.SetCell(pos, 0, new Vector2I(0, 4));
		}
		if (objects == UtilManager.Objects.DOOR)
		{
			TileData currentCell = _wallsLayer.GetCellTileData(pos);
			if(currentCell!=null && (bool)currentCell.GetCustomData("CanDoor")==true)
            {
                			if ((bool)currentCell.GetCustomData("Door") != true)
			{
				_wallsLayer.SetCell(pos, 0, new Vector2I(0, 4));
				DoorChecker doorChecker = (DoorChecker)_doorCheckerScene.Instantiate();
				_ySortLayer.AddChild(doorChecker);
				doorChecker.Setup(pos);
				doorChecker.OnChangeDoor += OnChangeDoor;
			}
            }



		}

		if (!new[] { UtilManager.Objects.WALLS, UtilManager.Objects.DOOR }.Contains(objects))
		{
			foreach (Items obj in GetTree().GetNodesInGroup(nameof(Items)))
			{
                if (obj.CanDelete(pos))
				{
					obj.QueueFree();
                }
			}

			Items item = (Items)_itemScene.Instantiate();
			item.Setup(objects);
			var targetGroup = GetNode<Node2D>("%CarpetLayer");
			if (objects == UtilManager.Objects.CARPET)
			{
				targetGroup.AddChild(item);
			}
			else
			{
				_ySortLayer.AddChild(item);
			}
			item.Position = pos * 64;
		}

	}

	private void OnBuildOverlayDelete(Vector2I pos)
	{
		foreach (Items item in GetTree().GetNodesInGroup(nameof(Items)))
		{
			if (item.CanDelete(pos))
			{
				item.QueueFree();
				return;
			}
		}

		TileData tileData = _wallsLayer.GetCellTileData(pos);
		if(tileData !=null && (bool)tileData.GetCustomData("Door")==true)
        {
            foreach (DoorChecker doorChecker in GetTree().GetNodesInGroup(nameof(DoorChecker)))
			{
				if(doorChecker.DoorCoords==pos)
                {
					doorChecker.QueueFree();
					_houseFloorLayer.SetCell(pos, 0, new Vector2I(1, 4));
					_wallsLayer.SetCellsTerrainConnect([pos], 0, 0);
					return;
                }
			}
        }


		_houseFloorLayer.EraseCell(pos);
		_wallsLayer.SetCellsTerrainConnect([pos], 0, -1);
	}

	private void OnChangeDoor(Vector2I pos, bool open)
	{
		if (open)
		{
			_wallsLayer.SetCell(pos, 0, new Vector2I(1, 1));
		}
		else
		{
			_wallsLayer.SetCell(pos, 0, new Vector2I(0, 4));
		}
	}

	// 	// 获取指定格子的 Tile 来源（通常是 TileSet 的 source ID）
	// int GetCellSourceId(Vector2I cell);

	// // 获取指定格子的图集坐标（即 atlas 坐标）
	// Vector2I GetCellAtlasCoords(Vector2I cell);

}
